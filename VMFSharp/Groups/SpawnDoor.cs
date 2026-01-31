using System.Numerics;
using VMFSharp.Entities;

namespace VMFSharp.Groups;

/// <summary>
/// Size variants for spawn doors.
/// </summary>
public enum SpawnDoorSize
{
    /// <summary>Small door (96 wide x 128 tall) - uses door_slide_door.mdl</summary>
    Small,
    /// <summary>Large door (192 wide x 128 tall) - uses door_slide_large_door.mdl</summary>
    Large
}

/// <summary>
/// Dimensional information about a spawn door for wall/geometry placement.
/// All values are in Source engine units relative to the door's position.
/// </summary>
public readonly struct SpawnDoorDimensions
{
    /// <summary>Width of the door opening (Y axis when facing +X).</summary>
    public float OpeningWidth { get; init; }
    
    /// <summary>Height of the door opening (Z axis).</summary>
    public float OpeningHeight { get; init; }
    
    /// <summary>Thickness of the door brush (X axis when facing +X).</summary>
    public float DoorThickness { get; init; }
    
    /// <summary>How far the trigger extends in front of the door (toward enemies).</summary>
    public float TriggerFrontDepth { get; init; }
    
    /// <summary>How far the trigger extends behind the door (toward spawn).</summary>
    public float TriggerBackDepth { get; init; }
    
    /// <summary>Width of the trigger zone (Y axis).</summary>
    public float TriggerWidth { get; init; }
    
    /// <summary>
    /// Half the opening width. Use this for placing walls on either side.
    /// Wall at +Y should start at Position.Y + HalfOpeningWidth.
    /// Wall at -Y should end at Position.Y - HalfOpeningWidth.
    /// </summary>
    public float HalfOpeningWidth => OpeningWidth / 2f;
    
    /// <summary>
    /// Gets the left edge position (negative Y) relative to door center.
    /// </summary>
    public float LeftEdgeOffset => -HalfOpeningWidth;
    
    /// <summary>
    /// Gets the right edge position (positive Y) relative to door center.
    /// </summary>
    public float RightEdgeOffset => HalfOpeningWidth;
}

/// <summary>
/// World-space placement info for walls around a spawn door.
/// All positions are in world coordinates, accounting for door position and rotation.
/// </summary>
public readonly struct SpawnDoorWallPlacement
{
    /// <summary>Door position (bottom center of opening).</summary>
    public Vector3 DoorPosition { get; init; }
    
    /// <summary>Unit vector pointing in the direction enemies approach from.</summary>
    public Vector3 Forward { get; init; }
    
    /// <summary>Unit vector pointing to the right side of the door (perpendicular to forward).</summary>
    public Vector3 Right { get; init; }
    
    /// <summary>Width of the door opening.</summary>
    public float OpeningWidth { get; init; }
    
    /// <summary>Height of the door opening.</summary>
    public float OpeningHeight { get; init; }
    
    /// <summary>
    /// World position of the left edge of the door opening (at floor level).
    /// Walls on the left should END at this X/Y position.
    /// </summary>
    public Vector3 LeftEdge => DoorPosition - Right * (OpeningWidth / 2f);
    
    /// <summary>
    /// World position of the right edge of the door opening (at floor level).
    /// Walls on the right should START at this X/Y position.
    /// </summary>
    public Vector3 RightEdge => DoorPosition + Right * (OpeningWidth / 2f);
    
    /// <summary>
    /// World position of the top of the door opening (at center X/Y).
    /// Walls above should START at this Z position.
    /// </summary>
    public Vector3 TopCenter => DoorPosition + new Vector3(0, 0, OpeningHeight);
    
    /// <summary>
    /// World position of top-left corner of the door opening.
    /// </summary>
    public Vector3 TopLeft => LeftEdge + new Vector3(0, 0, OpeningHeight);
    
    /// <summary>
    /// World position of top-right corner of the door opening.
    /// </summary>
    public Vector3 TopRight => RightEdge + new Vector3(0, 0, OpeningHeight);
    
    /// <summary>
    /// Creates a wall brush to the LEFT of the door.
    /// </summary>
    /// <param name="wallThickness">How thick the wall is (in the forward direction).</param>
    /// <param name="wallExtent">How far the wall extends to the left from the door edge.</param>
    /// <param name="wallHeight">Height of the wall.</param>
    /// <param name="material">Wall material.</param>
    /// <returns>A Brush for the left wall (add to Map.Solids).</returns>
    public Brush CreateLeftWall(float wallThickness, float wallExtent, float wallHeight, string material)
    {
        var edge = LeftEdge;
        var min = edge - Right * wallExtent - Forward * (wallThickness / 2f);
        var max = edge + Forward * (wallThickness / 2f) + new Vector3(0, 0, wallHeight);
        return Brush.CreateBox(min, max, material);
    }
    
    /// <summary>
    /// Creates a wall brush to the RIGHT of the door.
    /// </summary>
    /// <param name="wallThickness">How thick the wall is (in the forward direction).</param>
    /// <param name="wallExtent">How far the wall extends to the right from the door edge.</param>
    /// <param name="wallHeight">Height of the wall.</param>
    /// <param name="material">Wall material.</param>
    /// <returns>A Brush for the right wall (add to Map.Solids).</returns>
    public Brush CreateRightWall(float wallThickness, float wallExtent, float wallHeight, string material)
    {
        var edge = RightEdge;
        var min = edge - Forward * (wallThickness / 2f);
        var max = edge + Right * wallExtent + Forward * (wallThickness / 2f) + new Vector3(0, 0, wallHeight);
        return Brush.CreateBox(min, max, material);
    }
    
    /// <summary>
    /// Creates a wall brush ABOVE the door (lintel/header).
    /// </summary>
    /// <param name="wallThickness">How thick the wall is (in the forward direction).</param>
    /// <param name="wallHeight">Height of the wall above the door opening.</param>
    /// <param name="extraWidth">Extra width beyond the door opening on each side (0 = exactly door width).</param>
    /// <param name="material">Wall material.</param>
    /// <returns>A Brush for the wall above the door (add to Map.Solids).</returns>
    public Brush CreateTopWall(float wallThickness, float wallHeight, float extraWidth, string material)
    {
        var halfWidth = OpeningWidth / 2f + extraWidth;
        var min = DoorPosition - Right * halfWidth - Forward * (wallThickness / 2f) + new Vector3(0, 0, OpeningHeight);
        var max = DoorPosition + Right * halfWidth + Forward * (wallThickness / 2f) + new Vector3(0, 0, OpeningHeight + wallHeight);
        return Brush.CreateBox(min, max, material);
    }
}

/// <summary>
/// A team spawn door that slides open for teammates and blocks enemies.
/// Based on the 2fort-style door prefab with proper textures.
/// 
/// Components:
/// - trigger_multiple: Detects team players, opens/closes door
/// - func_door: Invisible brush that provides collision and movement (nodraw)
/// - prop_dynamic: Visual door model, parented to func_door
/// - func_respawnroomvisualizer: Blocks enemies, shows "no entry" overlay on front
/// - func_nobuild (x2): Prevents engineer buildings in door area
/// 
/// Coordinate system (when FacingYaw = 0, door faces +X):
/// - Position is at the bottom-center of the door opening
/// - +X is the direction enemies approach from (outside spawn)
/// - -X is inside the spawn room
/// - Y axis is the width of the door
/// - Z axis is up (door height)
/// </summary>
public class SpawnDoor : EntityGroup
{
    /// <summary>Team this door belongs to.</summary>
    public Team Team { get; set; } = Team.Blue;
    
    /// <summary>Size of the door.</summary>
    public SpawnDoorSize Size { get; set; } = SpawnDoorSize.Large;
    
    /// <summary>Name of the filter entity for this team (e.g., "filter_blue_team", "filter_red_team").</summary>
    public string? FilterName { get; set; }
    
    /// <summary>Name of the func_respawnroom this visualizer links to.</summary>
    public string? RespawnRoomName { get; set; }
    
    /// <summary>
    /// Facing direction of the door in degrees.
    /// 0 = door faces +X (enemies approach from +X, spawn room is -X)
    /// 90 = door faces +Y, 180 = faces -X, 270 = faces -Y
    /// </summary>
    public float FacingYaw { get; set; } = 0f;
    
    /// <summary>Whether to include the enemy blocker visualizer brush.</summary>
    public bool IncludeVisualizer { get; set; } = true;
    
    /// <summary>Whether to include func_nobuild zones.</summary>
    public bool IncludeNoBuild { get; set; } = true;
    
    /// <summary>Speed of the door in units per second.</summary>
    public float DoorSpeed { get; set; } = 500f;
    
    /// <summary>
    /// Gets the dimensional information for this door configuration.
    /// Use this for placing walls and other geometry around the door.
    /// </summary>
    public SpawnDoorDimensions Dimensions => Size switch
    {
        SpawnDoorSize.Small => new SpawnDoorDimensions
        {
            OpeningWidth = 96f,
            OpeningHeight = 128f,
            DoorThickness = 4f,
            TriggerFrontDepth = 64f,
            TriggerBackDepth = 112f,
            TriggerWidth = 256f
        },
        SpawnDoorSize.Large => new SpawnDoorDimensions
        {
            OpeningWidth = 192f,
            OpeningHeight = 128f,
            DoorThickness = 4f,
            TriggerFrontDepth = 64f,
            TriggerBackDepth = 112f,
            TriggerWidth = 256f
        },
        _ => throw new ArgumentOutOfRangeException()
    };

    /// <summary>
    /// Gets world-space wall placement information for this door.
    /// Call this AFTER setting Position and FacingYaw.
    /// </summary>
    /// <returns>A SpawnDoorWallPlacement with world coordinates for wall placement.</returns>
    public SpawnDoorWallPlacement GetWallPlacement()
    {
        var dim = Dimensions;
        var rad = (Rotation + FacingYaw) * MathF.PI / 180f;
        var cos = MathF.Cos(rad);
        var sin = MathF.Sin(rad);
        
        return new SpawnDoorWallPlacement
        {
            DoorPosition = Position,
            Forward = new Vector3(cos, sin, 0),
            Right = new Vector3(-sin, cos, 0),  // 90 degrees CCW from forward
            OpeningWidth = dim.OpeningWidth,
            OpeningHeight = dim.OpeningHeight
        };
    }

    /// <summary>Creates a spawn door for the specified team.</summary>
    public SpawnDoor(Team team)
    {
        Team = team;
        NamePrefix = team == Team.Red ? "door_red_" : "door_blue_";
        FilterName = team == Team.Red ? "filter_red_team" : "filter_blue_team";
    }

    /// <summary>Creates a Blue team spawn door (default).</summary>
    public SpawnDoor() : this(Team.Blue) { }

    /// <inheritdoc/>
    public override void Build()
    {
        Entities.Clear();
        Solids.Clear();

        var dim = Dimensions;
        var halfWidth = dim.OpeningWidth / 2f;
        var doorHeight = dim.OpeningHeight;
        var doorThickness = dim.DoorThickness;

        // Door model and prop offset based on size
        var (doorModel, propOffsetX) = Size switch
        {
            SpawnDoorSize.Small => ("models/props_gameplay/door_slide_door.mdl", 26f),
            SpawnDoorSize.Large => ("models/props_gameplay/door_slide_large_door.mdl", 26f),
            _ => ("models/props_gameplay/door_slide_large_door.mdl", 26f)
        };

        // ============================================================
        // 1. trigger_multiple - detects team players
        // ============================================================
        // Extends from -112 to +64 in X (front/back), -128 to +128 in Y, 0 to 128 in Z
        var trigger = new TriggerMultiple
        {
            Filtername = FilterName,
            Wait = 0,
            StartDisabled = StartDisabled.No,
            Clients = true // spawnflag 1
        };
        
        trigger.Connections.Add(new EntityConnection(
            "OnStartTouchAll", TransformName("func_door"), "Open", "", 0, false));
        trigger.Connections.Add(new EntityConnection(
            "OnEndTouchAll", TransformName("func_door"), "Close", "", 0, false));

        // Trigger brush: extends behind door (-X) and in front (+X)
        var triggerMin = new Vector3(-dim.TriggerBackDepth, -dim.TriggerWidth / 2f, 0);
        var triggerMax = new Vector3(dim.TriggerFrontDepth, dim.TriggerWidth / 2f, doorHeight);
        trigger.Solids.Add(EntityBrush.CreateTransformedBox(
            triggerMin, triggerMax, Position, Rotation + FacingYaw, EntityBrush.Trigger));
        Entities.Add(trigger);

        // ============================================================
        // 2. func_door - invisible collision brush that moves up
        // ============================================================
        var funcDoor = new FuncDoor
        {
            Targetname = TransformName("func_door"),
            Movedir = "-90 0 0", // Move up (pitch yaw roll)
            Speed = (int)DoorSpeed,
            Wait = -1, // Stay open until closed
            Lip = 4,
            Rendermode = Rendermode.Normal, // Normal render mode
            Rendercolor = new SourceColor(255, 255, 255)
        };

        // Door brush: thin rectangle, all nodraw
        var doorMin = new Vector3(-doorThickness / 2f, -halfWidth, 0);
        var doorMax = new Vector3(doorThickness / 2f, halfWidth, doorHeight);
        funcDoor.Solids.Add(EntityBrush.CreateTransformedBox(
            doorMin, doorMax, Position, Rotation + FacingYaw, EntityBrush.Nodraw));
        Entities.Add(funcDoor);

        // ============================================================
        // 3. prop_dynamic - visual door model parented to func_door
        // ============================================================
        // Prop is offset in front of the door brush - need to rotate by FacingYaw
        var propOffset = new Vector3(propOffsetX, 0, doorHeight / 2f);
        var rotatedPropOffset = RotateVectorByYaw(propOffset, FacingYaw);
        var doorProp = new PropDynamic
        {
            Origin = TransformPosition(rotatedPropOffset),
            Angles = TransformAngles(new Vector3(0, FacingYaw + 270f, 0)),
            Model = doorModel,
            Parentname = TransformName("func_door"),
            Solid = PropCollision.None,
            DisableShadows = false,
            Skin = Team == Team.Blue ? 0 : 1 // 0=blue, 1=red for door models
        };
        Entities.Add(doorProp);

        // ============================================================
        // 4. func_respawnroomvisualizer - blocks enemies, shows no entry
        // ============================================================
        if (IncludeVisualizer)
        {
            var visualizer = new FuncRespawnroomvisualizer
            {
                Targetname = TransformName("visualizer"),
                Respawnroomname = RespawnRoomName,
                SolidToEnemies = CtfOvertime.Yes,
                Solidity = Solidity.NeverSolid,
                SpawnFlags = 2 // Not sure what flag 2 is, but matching prefab
            };

            // Visualizer brush: 8 units thick, slightly smaller than door opening
            // Front face (+X when unrotated) gets the no_entry overlay
            var visHalfWidth = halfWidth - 4f; // Slightly narrower than door
            var visHeight = doorHeight - 8f; // Slightly shorter
            var visMin = new Vector3(-4f, -visHalfWidth, 0);
            var visMax = new Vector3(4f, visHalfWidth, visHeight);
            
            var visMaterials = new BoxMaterials
            {
                Right = "overlays/no_entry",  // +X face - facing enemies
                RightScale = 0.7f,            // Correct scale for no_entry overlay
                RightCentered = true,         // Center texture on face
                Left = EntityBrush.Nodraw,    // -X face - facing spawn room
                Front = EntityBrush.Nodraw,   // +Y face
                Back = EntityBrush.Nodraw,    // -Y face
                Top = EntityBrush.Nodraw,
                Bottom = EntityBrush.Nodraw
            };

            visualizer.Solids.Add(EntityBrush.CreateTransformedBox(
                visMin, visMax, Position, Rotation + FacingYaw, visMaterials));
            Entities.Add(visualizer);
        }

        // ============================================================
        // 5. func_nobuild zone - prevent engineer buildings at door
        // ============================================================
        if (IncludeNoBuild)
        {
            var nobuild = new FuncNobuild
            {
                TeamNum = Team.Any // Blocks both teams
            };
            var nbMin = new Vector3(-8f, -dim.TriggerWidth / 2f, 0);
            var nbMax = new Vector3(56f, dim.TriggerWidth / 2f, 64f);
            nobuild.Solids.Add(EntityBrush.CreateTransformedBox(
                nbMin, nbMax, Position, Rotation + FacingYaw, EntityBrush.Trigger));
            Entities.Add(nobuild);
        }
    }

    /// <summary>Creates a Red team spawn door at the specified position.</summary>
    public static SpawnDoor Red(Vector3 position, float facingYaw = 0f) =>
        (SpawnDoor)new SpawnDoor(Team.Red) { FacingYaw = facingYaw }.At(position);

    /// <summary>Creates a Blue team spawn door at the specified position.</summary>
    public static SpawnDoor Blue(Vector3 position, float facingYaw = 0f) =>
        (SpawnDoor)new SpawnDoor(Team.Blue) { FacingYaw = facingYaw }.At(position);
    
    /// <summary>
    /// Rotates a vector around the Z axis by the specified yaw angle.
    /// </summary>
    private static Vector3 RotateVectorByYaw(Vector3 v, float yawDegrees)
    {
        var rad = yawDegrees * MathF.PI / 180f;
        var cos = MathF.Cos(rad);
        var sin = MathF.Sin(rad);
        return new Vector3(
            v.X * cos - v.Y * sin,
            v.X * sin + v.Y * cos,
            v.Z);
    }
}
