# Spawn Doors in Team Fortress 2

Spawn doors are sliding doors at spawn room exits that automatically open for teammates and remain closed to enemies. They are commonly seen in maps like 2fort and most official TF2 maps.

## Components of a Spawn Door

A complete spawn door consists of multiple entities working together:

| Entity | Purpose |
|--------|---------|
| `trigger_multiple` | Detects when team players approach to open/close the door |
| `func_door` | Invisible brush that provides collision and vertical movement |
| `prop_dynamic` | Visual door model, parented to func_door |
| `func_respawnroomvisualizer` | Blocks enemies, shows "no entry" overlay |
| `func_nobuild` | Prevents engineer buildings in the doorway |
| `filter_activator_tfteam` | Team filter for the trigger |

---

## Door Models

TF2 includes two sliding door models:

| Model | Width | Usage |
|-------|-------|-------|
| `models/props_gameplay/door_slide_door.mdl` | 96 units | Small doorways |
| `models/props_gameplay/door_slide_large_door.mdl` | 192 units | Standard doorways |

Both models:
- Skin 0 = BLU team
- Skin 1 = RED team
- Height: 128 units

---

## Coordinate System

When setting up a spawn door:

- **Position** is at the bottom-center of the door opening (floor level)
- **Facing direction** determines which way enemies approach from
- The door slides **upward** to open (movedir: -90 0 0)

```
       Enemies approach from this side
                    |
                    v
    +---------------+---------------+
    |               |               |
    |   LEFT WALL   | DOOR OPENING  |   RIGHT WALL
    |               |  (192 wide)   |
    +---------------+---------------+
                    ^
                    |
              Door Position
           (bottom-center, floor level)
```

---

## Door Opening Dimensions

### Large Door (Standard)
- Opening width: **192 units**
- Opening height: **128 units**
- Half-width: **96 units** (distance from center to edge)

### Small Door
- Opening width: **96 units**
- Opening height: **128 units**
- Half-width: **48 units**

---

## Recommended Spawn Room Dimensions

For a comfortable spawn room that fits a large door with walls on either side:

| Dimension | Recommended | Notes |
|-----------|-------------|-------|
| **Width** | 512 units | Fits door (192) + side walls (160 each) |
| **Depth** | 640 units | Room for 16 spawns + resupply cabinet |
| **Height** | 384 units | ~3x player height, comfortable ceiling |
| **Wall thickness** | 16 units | Standard brush thickness |

### Why These Dimensions?

**Width = 512:**
- Large door is 192 wide
- Leaves `(512 - 192) / 2 = 160` units per side wall
- Not too cramped, not wastefully wide

**Depth = 640:**
- 128 units for the door/entry area
- ~384 units for spawn point grid (4 rows x 96 spacing)
- ~128 units for resupply cabinet area at back

**Height = 384:**
- Player height is ~83 units (standing), ~62 units (crouching)
- 384 = comfortable headroom for jumping
- Matches most TF2 interior spaces

---

## Resupply Cabinet Dimensions

The resupply locker model (`models/props_gameplay/resupply_locker.mdl`):

| Dimension | Size | Notes |
|-----------|------|-------|
| Width | 64 units | Side-to-side |
| Depth | 32 units | Front-to-back |
| Height | 128 units | Floor to top |

### Placement Rules

- **Wall offset:** Place origin **32 units** from the wall (cabinet sits flush)
- **Origin:** At floor level, centered on the model
- **Facing:** Rotate so the front faces into the room (away from wall)
- **Skin:** 0 = BLU, 1 = RED

### func_regenerate Zone

The regeneration brush should:
- Cover the cabinet area
- Extend **in front** of the cabinet where players stand
- Typical size: ~96x128x128 (cabinet + standing room)

```csharp
// Cabinet against back wall, centered
float cabinetX = roomMinX + 32f;  // 32 units from back wall
float cabinetY = 0f;              // Centered

var cabinet = new PropDynamic
{
    Targetname = "resupply_red",
    Origin = new Vector3(cabinetX, cabinetY, floorZ),
    Angles = new Vector3(0, 0, 0),  // Face +X (into room)
    Model = "models/props_gameplay/resupply_locker.mdl",
    Skin = 1  // RED team
};

// Regen zone extends in front of cabinet
var regen = new FuncRegenerate
{
    TeamNum = Team.Red,
    Associatedmodel = "resupply_red"
};
regen.Solids.Add(EntityBrush.CreateBox(
    new Vector3(cabinetX - 32f, cabinetY - 64f, floorZ),
    new Vector3(cabinetX + 64f, cabinetY + 64f, floorZ + 128f),
    EntityBrush.Trigger));
```

---

## Wall Placement Around Doors

When placing walls around a spawn door, you need to account for:

1. **Side walls** must not overlap the door opening
2. **Wall above the door** starts at the top of the opening (128 units up)
3. **Rotation** affects where edges are in world space

### Key Measurements (Large Door)

```
                    +------------------+
                    |   WALL ABOVE     |  Z = Position.Z + 128 and up
                    +------------------+
    +---------------+                  +---------------+
    |               |                  |               |
    |  LEFT WALL    |   DOOR OPENING   |  RIGHT WALL   |
    |               |    192 x 128     |               |
    |               |                  |               |
    +---------------+------------------+---------------+
                    ^
              Position (0,0,floorZ)
    
    Left edge:  Position - Right * 96
    Right edge: Position + Right * 96
    Top:        Position.Z + 128
```

Where `Right` is the perpendicular direction to the door's facing direction.

---

## VMFSharp API

### Creating a Spawn Door

```csharp
var door = new SpawnDoor(Team.Blue)
{
    Size = SpawnDoorSize.Large,           // or SpawnDoorSize.Small
    FacingYaw = 0,                        // 0=+X, 90=+Y, 180=-X, 270=-Y
    RespawnRoomName = "respawnroom_blue", // Links to func_respawnroom
    FilterName = "filter_blue_team",      // Team filter entity name
    IncludeVisualizer = true,             // Include the no-entry blocker
    IncludeNoBuild = true,                // Include engineer building blocker
    DoorSpeed = 500f                      // Units per second
};

door.At(new Vector3(0, 0, 64));  // Position at floor level
door.Build();
door.AddToMap(map);
```

### Getting Wall Placement Info

After positioning the door, use `GetWallPlacement()` to get world-space coordinates:

```csharp
var walls = door.GetWallPlacement();

// World-space positions (accounts for rotation!)
Vector3 leftEdge = walls.LeftEdge;      // Where left wall should end
Vector3 rightEdge = walls.RightEdge;    // Where right wall should start
Vector3 topCenter = walls.TopCenter;    // Top of opening

// Direction vectors
Vector3 forward = walls.Forward;        // Direction enemies approach from
Vector3 right = walls.Right;            // Perpendicular to forward
```

### Creating Walls with Helper Methods

```csharp
var walls = door.GetWallPlacement();

// Left wall: extends 128 units to the left, 256 tall, 16 thick
map.Solids.Add(walls.CreateLeftWall(
    wallThickness: 16f,
    wallExtent: 128f,
    wallHeight: 256f,
    material: "concrete/concretewall001a"));

// Right wall: extends 128 units to the right
map.Solids.Add(walls.CreateRightWall(
    wallThickness: 16f,
    wallExtent: 128f,
    wallHeight: 256f,
    material: "concrete/concretewall001a"));

// Wall above door: 64 units tall, extends 128 units past door on each side
map.Solids.Add(walls.CreateTopWall(
    wallThickness: 16f,
    wallHeight: 64f,
    extraWidth: 128f,
    material: "concrete/concretewall001a"));
```

### SpawnDoorWallPlacement Properties

| Property | Type | Description |
|----------|------|-------------|
| `DoorPosition` | Vector3 | Bottom-center of door opening |
| `Forward` | Vector3 | Unit vector toward enemies |
| `Right` | Vector3 | Unit vector perpendicular to forward |
| `OpeningWidth` | float | 192 (large) or 96 (small) |
| `OpeningHeight` | float | 128 |
| `LeftEdge` | Vector3 | World position of left edge (floor level) |
| `RightEdge` | Vector3 | World position of right edge (floor level) |
| `TopCenter` | Vector3 | World position at top center of opening |
| `TopLeft` | Vector3 | World position of top-left corner |
| `TopRight` | Vector3 | World position of top-right corner |

---

## Example: Door Facing Different Directions

```csharp
// Door facing +X (enemies approach from +X)
var door1 = SpawnDoor.Blue(new Vector3(0, 0, 64), facingYaw: 0);

// Door facing +Y (enemies approach from +Y)  
var door2 = SpawnDoor.Blue(new Vector3(0, 0, 64), facingYaw: 90);

// Door facing -X (enemies approach from -X)
var door3 = SpawnDoor.Red(new Vector3(0, 0, 64), facingYaw: 180);

// Door facing -Y (enemies approach from -Y)
var door4 = SpawnDoor.Red(new Vector3(0, 0, 64), facingYaw: 270);
```

---

## The No-Entry Visualizer

The `func_respawnroomvisualizer` component:

- Uses `overlays/no_entry` texture on the enemy-facing side
- Texture is automatically centered on the face
- Scale is set to 0.7 for proper sizing
- Blocks enemy players but not projectiles
- Linked to the spawn room via `respawnroomname`

---

## Required Support Entities

Don't forget to add the team filter entity:

```csharp
var filterBlue = new FilterActivatorTfteam
{
    Targetname = "filter_blue_team",
    TeamNum = Team.Blue
};
map.Entities.Add(filterBlue);

var filterRed = new FilterActivatorTfteam
{
    Targetname = "filter_red_team", 
    TeamNum = Team.Red
};
map.Entities.Add(filterRed);
```

---

## Concrete Example: Cutting a Door-Shaped Hole in a Wall

Imagine your spawn room is a box. The **back wall** is `512 x 16 x 384` (width x thickness x height). The **front wall** needs to be identical in size, but with a spawn door cut out of it.

```
BACK WALL (solid):                 FRONT WALL (with door hole):
+------------------------+         +------+---------+------+
|                        |         | LEFT |         | RIGHT|
|       512 x 384        |         | WALL |  DOOR   | WALL |
|        (solid)         |         | 160w | 192x128 | 160w |
|                        |         |      |         |      |
+------------------------+         +------+         +------+
                                   |    WALL ABOVE        |
                                   |   192w x 256h        |
                                   +------+---------+------+
```

### The Math

- Back wall: **512** wide x **384** tall (recommended dimensions)
- Door opening: **192** wide x **128** tall
- Remaining width: `512 - 192 = 320` units, split evenly = **160** per side
- Remaining height above door: `384 - 128 = 256` units

### The Code

```csharp
// Room dimensions (recommended sizes)
float wallWidth = 512f;       // Recommended width
float wallThickness = 16f;    // Standard wall thickness
float wallHeight = 384f;      // Recommended height
float floorZ = 0f;

// Door will be centered in the wall
var doorPosition = new Vector3(0, 0, floorZ);  // Adjust X/Y for your room

// Create the spawn door
var door = new SpawnDoor(Team.Blue)
{
    Size = SpawnDoorSize.Large,  // 192 wide x 128 tall
    FacingYaw = 0,               // Facing +X (enemies approach from +X)
    RespawnRoomName = "respawnroom_blue",
    FilterName = "filter_blue_team"
};
door.At(doorPosition);
door.Build();
door.AddToMap(map);

// Get wall placement info
var walls = door.GetWallPlacement();
var dim = door.Dimensions;

// Calculate how much wall space is left on each side
float sideWallExtent = (wallWidth - dim.OpeningWidth) / 2f;  // (512 - 192) / 2 = 160

// Calculate wall height above door
float aboveWallHeight = wallHeight - dim.OpeningHeight;  // 384 - 128 = 256

string wallMaterial = "concrete/concretewall001a";

// LEFT WALL: 160 wide x 384 tall
map.Solids.Add(walls.CreateLeftWall(
    wallThickness: wallThickness,    // 16
    wallExtent: sideWallExtent,      // 160
    wallHeight: wallHeight,          // 384 (full height)
    material: wallMaterial));

// RIGHT WALL: 160 wide x 384 tall  
map.Solids.Add(walls.CreateRightWall(
    wallThickness: wallThickness,    // 16
    wallExtent: sideWallExtent,      // 160
    wallHeight: wallHeight,          // 384 (full height)
    material: wallMaterial));

// WALL ABOVE DOOR: 192 wide x 256 tall (just fills the gap above the door)
map.Solids.Add(walls.CreateTopWall(
    wallThickness: wallThickness,    // 16
    wallHeight: aboveWallHeight,     // 256
    extraWidth: 0f,                  // 0 = exactly door width, no overlap with side walls
    material: wallMaterial));
```

### Result

You now have three brushes that together form a wall identical in outer dimensions to the back wall (512 x 16 x 384), but with a 192 x 128 door opening cut out of the bottom-center.

```
        +-------------------------+
        |   WALL ABOVE (256h)     |  Z = 128 to 384
        +------+-----------+------+
        |      |           |      |
        | LEFT |   DOOR    | RIGHT|  Z = 0 to 384 (sides)
        | 160w |   192w    | 160w |  Z = 0 to 128 (door opening)
        |      |           |      |
        +------+-----------+------+
        
        Total width: 160 + 192 + 160 = 512
```

### With Rotation

The same code works for any `FacingYaw`. If the door faces +Y instead:

```csharp
door.FacingYaw = 90;  // Now facing +Y
```

The `GetWallPlacement()` method returns rotated `Forward` and `Right` vectors, so `CreateLeftWall`, `CreateRightWall`, and `CreateTopWall` automatically place the walls correctly in world space.

---

## Common Issues

### Door doesn't open
- Check that the `FilterName` matches the team filter's targetname
- Verify the trigger brush covers the area where players walk

### No-entry texture misaligned
- The texture should be automatically centered
- If manually creating visualizers, use scale 0.7 and enable centering

### Players can walk through closed door
- The `func_door` brush provides the collision
- Make sure it spans the full door opening

### Enemy can enter spawn
- The `func_respawnroomvisualizer` must be linked to a `func_respawnroom`
- Check `solid_to_enemies` is enabled

---

## References

- 2fort spawn doors as reference implementation
- `models/props_gameplay/door_slide_large_door.mdl`
- `models/props_gameplay/door_slide_door.mdl`
