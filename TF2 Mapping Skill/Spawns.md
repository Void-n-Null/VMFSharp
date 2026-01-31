# Spawns in Team Fortress 2

Spawns in TF2 are composed of multiple interconnected entities that work together to create functional spawn rooms.

## Entity Overview

| Entity | Type | Purpose |
|--------|------|---------|
| `info_player_teamspawn` | Point | The actual spawn point where players appear |
| `func_respawnroom` | Brush | Defines the spawn room area with special properties |
| `func_respawnroomvisualizer` | Brush | Creates the one-way barrier that blocks enemies |
| `func_regenerate` | Brush | Resupply cabinet area that restores health/ammo |

---

## info_player_teamspawn

**Type:** Point Entity

The spawn point where players appear after respawning.

### Critical Placement Rules

1. **Height:** Must be at least **8-16 units above the floor**
   - The entity searches for surfaces below its origin
   - If flush with a surface, it looks for a valid spawn point *under* that brush
   - If it can't find one, the spawn point is invalidated

2. **Spacing:** Must have at least **32 units of space** on all sides from other spawn entities

3. **Quantity:** A standard map should have at least **16 spawn points per team** to account for 32-player servers

### Key Properties

| Property | Type | Description |
|----------|------|-------------|
| `TeamNum` | int | Team assignment: 2 = RED, 3 = BLU |
| `controlpoint` | string | Associated control point (for A/D maps) |
| `SpawnMode` | int | 0 = Normal, 1 = Triggered (via trigger_player_respawn_override) |
| `round_bluespawn` | string | Blue spawn when associated round is active |
| `round_redspawn` | string | Red spawn when associated round is active |
| `StartDisabled` | bool | Start disabled until enabled via I/O |

### Spawnflags (Class Restrictions)

You can restrict which classes can use a spawn point:

| Flag | Value | Class |
|------|-------|-------|
| Scout | 1 | Scout only |
| Sniper | 2 | Sniper only |
| Soldier | 4 | Soldier only |
| Demoman | 8 | Demoman only |
| Medic | 16 | Medic only |
| Heavy | 32 | Heavy only |
| Pyro | 64 | Pyro only |
| Spy | 128 | Spy only |
| Engineer | 256 | Engineer only |

If no flags are set, all classes can spawn there.

### Common Error

```
EntSelectSpawnPoint(): No valid spawns for class #TF_Class_Name_Scout on team X found, even though at least one spawn entity exists.
```

This means spawns are either:
- Too low (not 8+ units above floor)
- Too close together (< 32 units apart)
- Wrong team number

---

## func_respawnroom

**Type:** Brush Entity

Defines the spawn room area. This is NOT just for visuals - it has important gameplay effects.

### Spawn Room Properties

When players are inside a `func_respawnroom`:

- **Instant class/loadout change:** Players can switch class and respawn immediately
- **No building:** Engineers cannot build (like `func_nobuild`)
- **Flag drop:** Players carrying enemy intel are forced to drop it
- **Powerup drop:** Players with powerups are forced to drop them
- **MvM spawn protection:** Bots receive spawn protection

### Key Properties

| Property | Type | Description |
|----------|------|-------------|
| `TeamNum` | int | Team assignment: 2 = RED, 3 = BLU |
| `targetname` | string | Name for linking to visualizers |
| `StartDisabled` | bool | Start disabled |

### Important Notes

- The brush should cover the entire spawn room interior
- Use `tools/toolstrigger` material
- Must be linked to `func_respawnroomvisualizer` entities

---

## func_respawnroomvisualizer

**Type:** Brush Entity

Creates the one-way barrier at spawn room exits that:
- Blocks enemy players from entering
- Allows friendly players to pass through
- Fades in as enemies approach, fades out as they move away
- Does NOT block weapon fire (hitscan or projectiles)

### Key Properties

| Property | Type | Description |
|----------|------|-------------|
| `respawnroomname` | string | The `func_respawnroom` this visualizer is linked to |
| `solid_to_enemies` | bool | Whether the barrier is solid to enemies (default: yes) |
| `solidity` | int | 0 = Toggle, 1 = Never Solid, 2 = Always Solid |

### Materials

Use the special spawn room door materials that have the fade proxy:
- `models/props_gameplay/resupply_door_red`
- `models/props_gameplay/resupply_door_blue`

Or any material with the `RespawnRoomVisualizer` material proxy.

### Humiliation Period

During the humiliation period (after round end), the winning team can pass through enemy spawn barriers.

---

## func_regenerate

**Type:** Brush Entity

The resupply/regeneration zone - the functional part of the resupply cabinet.

### What It Does

When players on the matching team enter this brush:
- Full health restored
- Full ammo restored  
- Metal restored (for Engineers)
- Cloak restored (for Spies)

### Key Properties

| Property | Type | Description |
|----------|------|-------------|
| `TeamNum` | int | Team assignment: 2 = RED, 3 = BLU |
| `associatedmodel` | string | The `prop_dynamic` resupply cabinet model |

### Notes

- Does NOT function in Arena mode
- Should be placed around the resupply cabinet prop
- Use `tools/toolstrigger` material

---

## Complete Spawn Room Setup

A fully functional spawn room requires:

1. **Physical room geometry** (walls, floor, ceiling)
2. **info_player_teamspawn** entities (16+ per team, 8+ units above floor)
3. **func_respawnroom** brush covering the interior
4. **func_respawnroomvisualizer** at each exit
5. **func_regenerate** around the resupply cabinet
6. **prop_dynamic** resupply cabinet model

### Typical Layout

```
+----------------------------------+
|                                  |
|  [spawn] [spawn] [spawn]         |
|                                  |
|  [spawn] [spawn] [spawn]    [R]  |  <-- R = resupply cabinet with func_regenerate
|                                  |
|  [spawn] [spawn] [spawn]         |
|                                  |
+======EXIT=======+----------------+
       ↑
  func_respawnroomvisualizer
  (one-way barrier)
```

---

## See Also

- [SpawnDoors.md](SpawnDoors.md) - Detailed guide on spawn door setup and wall placement

---

## References

- https://web.archive.org/web/2024/https://developer.valvesoftware.com/wiki/Info_player_teamspawn
- https://web.archive.org/web/2024/https://developer.valvesoftware.com/wiki/Func_respawnroom
- https://web.archive.org/web/2024/https://developer.valvesoftware.com/wiki/Func_respawnroomvisualizer
- https://web.archive.org/web/2024/https://developer.valvesoftware.com/wiki/Func_regenerate
