# VMFSharp Mapping Notes

Common gotchas and requirements when creating TF2 maps programmatically.

## Quick Start

**Always use a game mode-specific map class** instead of the base `Map` class:

```csharp
// For CTF maps:
var map = new CTFMap { Skyname = "sky_tf2_04" };

// Add your geometry, entities, etc...

// This will THROW if you forgot any required entities:
var vmf = map.ToVmf();
```

Available game mode maps:
- `CTFMap` - Capture The Flag (validates flags, capture zones, spawns)

---

## Game Mode Maps (Validated Maps)

VMFSharp provides **game mode-specific map classes** that validate your map has all required entities before generating VMF output. This catches missing requirements at runtime before you waste time compiling a broken map.

### Why Use Game Mode Maps?

Instead of using the base `Map` class directly, use a game mode-specific class like `CTFMap`:

```csharp
// BAD: No validation - you might forget required entities
var map = new Map();
map.Entities.Add(new InfoPlayerTeamspawn(...));
// Oops! Forgot flags, capture zones, etc.
// Map will compile but won't work in-game

// GOOD: Validation catches missing requirements
var map = new CTFMap();
map.Entities.Add(new InfoPlayerTeamspawn(...));
map.ToVmf(); // THROWS: "CTFMap validation failed: CTF requires an item_teamflag for Red team"
```

### Available Game Mode Maps

| Class | Game Mode | Required Entities |
|-------|-----------|-------------------|
| `CTFMap` | Capture The Flag | Spawns (both teams), Flags (both teams), Capture zones (both teams with geometry) |

### How Validation Works

When you call `ToVmf()` on a game mode map, it:
1. Runs all validation rules for that game mode
2. Collects errors (missing requirements) and warnings (potential issues)
3. **Throws `InvalidOperationException`** if any errors exist
4. Only generates VMF if validation passes

```csharp
var map = new CTFMap();

// Add some entities but forget the Blue flag...
map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(0, 0, 16), Team.Red));
map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(100, 0, 16), Team.Blue));
map.Entities.Add(new ItemTeamflag(new Vector3(0, 0, 8), Team.Red));
// Missing: Blue flag, both capture zones

try
{
    var vmf = map.ToVmf();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
    // Output:
    // CTFMap validation failed with 3 error(s):
    //   1. CTF requires an item_teamflag for Blue team
    //   2. CTF requires a func_capturezone for Red team
    //   3. CTF requires a func_capturezone for Blue team
}
```

### Non-Throwing Validation with TryValidate

If you want to check validity without exceptions (e.g., for UI feedback):

```csharp
var map = new CTFMap();
// ... add entities ...

if (map.TryValidate(out var errors))
{
    Console.WriteLine("Map is valid!");
    var vmf = map.ToVmf();
}
else
{
    Console.WriteLine("Map has issues:");
    foreach (var error in errors)
        Console.WriteLine($"  - {error}");
}
```

### Errors vs Warnings

The validation system distinguishes between:
- **Errors**: Missing required entities. Map will NOT generate.
- **Warnings**: Potential issues (e.g., spawn too low). Map will still generate, but warnings are reported.

```csharp
var map = new CTFMap();
// ... add all required entities ...

// Add a spawn that's too low (below 8 units)
map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(50, 0, 2), Team.Red));

map.TryValidate(out var issues);
// issues contains: "Warning: info_player_teamspawn at (50, 0, 2) may be too low..."
// But map.ToVmf() will still succeed because it's just a warning
```

### Creating Your Own Game Mode Map

To create a validated map for a new game mode, inherit from `GameModeMap`:

```csharp
public class KOTHMap : GameModeMap
{
    protected override void Validate(ValidationContext context)
    {
        base.Validate(context);
        
        // Reusable validations from base class
        RequireTeamSpawns(context);           // Red + Blue spawns
        ValidateSpawnHeights(context);        // Warn if spawns too low
        
        // KOTH-specific validations
        var controlPoint = Entities.OfType<TeamControlPoint>().FirstOrDefault();
        if (controlPoint == null)
            context.AddError("KOTH requires a team_control_point");
            
        // ... more KOTH-specific checks ...
    }
}
```

### Reusable Validation Helpers

`GameModeMap` provides these helper methods for common validations:

| Method | Description |
|--------|-------------|
| `RequireTeamSpawn(context, team)` | Require spawn for specific team |
| `RequireTeamSpawns(context)` | Require spawns for Red and Blue |
| `ValidateSpawnHeights(context, minHeight)` | Warn if spawns below threshold |
| `RequireBrushGeometry(context, entity, description)` | Error if brush entity has no geometry |

## Brush Entities vs Point Entities

VMFSharp supports two types of entities:

### Point Entities
Most entities (spawns, pickups, lights) are **point entities** - they have an origin position but no geometry.

```csharp
// Point entities have a position
map.Entities.Add(new InfoPlayerTeamspawn(new Vector3(0, 0, 16), Team.Red));
```

### Brush Entities
Some entities like triggers and func_ entities are **brush entities** - they contain geometry that defines their volume.

```csharp
// Brush entities need geometry added via Solids
var captureZone = new FuncCapturezone { TeamNum = Team.Red };
captureZone.Solids.Add(EntityBrush.CreateBox(min, max));
map.Entities.Add(captureZone);
```

Use `EntityBrush.CreateBox()` to create brush volumes for entities. Common materials:
- `EntityBrush.Trigger` - Invisible trigger volume (default)
- `EntityBrush.Clip` - Player clip (invisible solid)
- `EntityBrush.Nodraw` - Invisible solid surface
- `EntityBrush.Skip` - Skipped by compiler

## Entity Placement

### info_player_teamspawn

**CRITICAL**: Spawn points MUST be placed at least **8 units above the floor**, or players will spawn stuck in the ground and the spawn point will be considered invalid.

```csharp
// WRONG - players will get stuck
new InfoPlayerTeamspawn(new Vector3(0, 0, 0), Team.Red);

// CORRECT - 16 units above floor gives comfortable clearance
new InfoPlayerTeamspawn(new Vector3(0, 0, 16), Team.Red);
```

Error you'll see if spawns are too low:
```
EntSelectSpawnPoint(): No valid spawns for class #TF_Class_Name_Scout on team X found, even though at least one spawn entity exists.
```

### item_teamflag

Intel briefcases should also be raised slightly above the floor (8+ units) to ensure proper pickup detection.

```csharp
new ItemTeamflag(new Vector3(0, 0, 8), Team.Red);
```

## Skybox Requirements

Maps must be fully sealed with `tools/toolsskybox` brushes or you'll get a leak. The skybox should completely enclose all playable areas and entities.

**CRITICAL**: The skybox floor must be BELOW any play area floors, not overlapping them. Overlapping brushes cause Z-fighting (flickering textures).

### TF2 Skybox List

Each skybox has specific `light_environment` settings (`_light` and `_ambient` values) that match the skybox texture. Using mismatched values will result in incorrect lighting.

See the full list of TF2 skyboxes and their lighting values at:
https://web.archive.org/web/2024/https://developer.valvesoftware.com/wiki/Team_Fortress_2_Sky_List

(The direct Valve wiki link may be blocked by bot protection, so use the Web Archive link above.)

```csharp
var map = new CTFMap { Skyname = "sky_tf2_04" };
```

```csharp
// WRONG - skybox floor overlaps play floor, causes Z-fighting
var skyFloor = Brush.CreateBox(new Vector3(-2048, -2048, -64), new Vector3(2048, 2048, 0), skyMat);
var playFloor = Brush.CreateBox(new Vector3(-1024, -512, -64), new Vector3(1024, 512, 0), floorMat);

// CORRECT - skybox floor is below play floor
var skyFloor = Brush.CreateBox(new Vector3(-2048, -2048, -192), new Vector3(2048, 2048, -128), skyMat);
var playFloor = Brush.CreateBox(new Vector3(-1024, -512, -64), new Vector3(1024, 512, 0), floorMat);
```

## CTF (Capture The Flag)

Use `CTFMap` to create CTF maps with automatic validation:

```csharp
var map = new CTFMap { Skyname = "sky_tf2_04" };

// Required entities (CTFMap will error if any are missing):
// - info_player_teamspawn (at least one per team)
// - item_teamflag (one per team)
// - func_capturezone (one per team, with brush geometry)

// Optional but recommended:
// - light_environment (for outdoor lighting)
// - tf_gamerules (game mode settings)
```

### CTF Entity Checklist

| Entity | Red Team | Blue Team | Notes |
|--------|----------|-----------|-------|
| `info_player_teamspawn` | Required (1+) | Required (1+) | 8+ units above floor |
| `item_teamflag` | Required | Required | The intel briefcase |
| `func_capturezone` | Required | Required | Must have brush geometry |

### func_capturezone

Capture zones are **brush entities** that define where players return enemy flags. Each team needs a capture zone near their own flag.

```csharp
// Red capture zone - near Red's intel, where Red players return Blue's flag
var redCaptureZone = new FuncCapturezone { TeamNum = Team.Red };
redCaptureZone.Solids.Add(EntityBrush.CreateBox(
    new Vector3(-864, -64, 0),   // min corner
    new Vector3(-736, 64, 128))); // max corner (128 units tall)
map.Entities.Add(redCaptureZone);

// Blue capture zone - near Blue's intel, where Blue players return Red's flag
var blueCaptureZone = new FuncCapturezone { TeamNum = Team.Blue };
blueCaptureZone.Solids.Add(EntityBrush.CreateBox(
    new Vector3(736, -64, 0),
    new Vector3(864, 64, 128)));
map.Entities.Add(blueCaptureZone);
```

**Key points:**
- Use `EntityBrush.CreateBox()` to create the trigger volume
- Material defaults to `tools/toolstrigger` for trigger entities
- Place near the team's own flag (where they return enemy flags)
- Make the zone large enough for players to enter easily (at least 128x128x128)
