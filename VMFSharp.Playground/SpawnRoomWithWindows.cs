using System.Numerics;
using VMFSharp;
using VMFSharp.Entities;
using VMFSharp.Groups;
using VMFSharp.Materials;

namespace VMFSharp.Playground;

/// <summary>
/// Demonstrates creating a TF2 spawn room with windows using the Carve tool.
/// 
/// Based on TF2 Mapping Skill guidelines:
/// - Room: 512w x 640d x 384h (recommended dimensions)
/// - 16 spawn points, 12 units above floor, 64+ apart
/// - func_respawnroom covering interior
/// - Resupply cabinet with func_regenerate
/// - Spawn door with func_respawnroomvisualizer
/// - WINDOWS carved into side walls with glass fill!
/// </summary>
public static class SpawnRoomWithWindows
{
    // Room dimensions (TF2 recommended)
    private const float RoomWidth = 512f;       // Y axis
    private const float RoomDepth = 640f;       // X axis (back to front)
    private const float RoomHeight = 384f;      // Z axis
    private const float WallThickness = 16f;
    private const float FloorZ = 0f;
    
    // Window dimensions
    private const float WindowWidth = 128f;
    private const float WindowHeight = 96f;
    private const float WindowSillHeight = 80f;  // Height from floor to bottom of window
    
    // Materials
    private static readonly string WallMat = Mat.CONCRETE.Concretewall007;
    private static readonly string FloorMat = Mat.CONCRETE.Concretefloor002;
    private static readonly string CeilingMat = Mat.CONCRETE.Ceiling01;
    private static readonly string GlassMat = Mat.GLASS.Glasswindow001a;
    private static readonly string SkyMat = Mat.TOOLS.Toolsskybox;
    
    public static void Main(string[] args)
    {
        Console.WriteLine("=== TF2 Spawn Room with Carved Windows ===\n");
        
        var map = new Map { Skyname = "sky_hydro_01" };
        
        // Create skybox
        CreateSkybox(map);
        
        // Room bounds (interior)
        float roomMinX = -RoomDepth;      // Back wall
        float roomMaxX = 0f;              // Front wall (door side)
        float roomMinY = -RoomWidth / 2f; // Left wall
        float roomMaxY = RoomWidth / 2f;  // Right wall
        
        Console.WriteLine("Building solid spawn room structure...");
        Console.WriteLine($"  Dimensions: {RoomWidth}w x {RoomDepth}d x {RoomHeight}h");
        
        // ============================================================
        // STEP 1: Build solid room structure (floor, ceiling, 4 walls)
        // ============================================================
        
        // Floor
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX - WallThickness, roomMinY - WallThickness, FloorZ - WallThickness),
            new Vector3(roomMaxX + WallThickness, roomMaxY + WallThickness, FloorZ),
            FloorMat));
        
        // Ceiling
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX - WallThickness, roomMinY - WallThickness, RoomHeight),
            new Vector3(roomMaxX + WallThickness, roomMaxY + WallThickness, RoomHeight + WallThickness),
            CeilingMat));
        
        // Back wall (solid, no openings)
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX - WallThickness, roomMinY - WallThickness, FloorZ),
            new Vector3(roomMinX, roomMaxY + WallThickness, RoomHeight),
            WallMat));
        
        // Left wall (will have windows carved)
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX, roomMinY - WallThickness, FloorZ),
            new Vector3(roomMaxX, roomMinY, RoomHeight),
            WallMat));
        
        // Right wall (will have windows carved)
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX, roomMaxY, FloorZ),
            new Vector3(roomMaxX, roomMaxY + WallThickness, RoomHeight),
            WallMat));
        
        // Front wall will be built around the spawn door (see below)
        
        int solidCountBeforeCarve = map.Solids.Count;
        Console.WriteLine($"  Solid count after basic structure: {solidCountBeforeCarve}");
        
        // ============================================================
        // STEP 2: Carve windows into side walls!
        // ============================================================
        Console.WriteLine("\nCarving windows into side walls...");
        
        // Left wall windows (3 windows evenly spaced along the depth)
        float windowSpacing = RoomDepth / 4f;  // 160 units between windows
        
        for (int i = 1; i <= 3; i++)
        {
            float windowCenterX = roomMinX + (i * windowSpacing);
            
            var result = map.Carve(
                new Vector3(windowCenterX - WindowWidth / 2, roomMinY - WallThickness - 1, FloorZ + WindowSillHeight),
                new Vector3(windowCenterX + WindowWidth / 2, roomMinY + 1, FloorZ + WindowSillHeight + WindowHeight),
                GlassMat
            );
            Console.WriteLine($"  Left window {i}: Carved {result.SolidsCarved}, created {result.SolidsCreated} pieces, {result.FillCount} glass");
        }
        
        // Right wall windows (3 windows mirroring the left)
        for (int i = 1; i <= 3; i++)
        {
            float windowCenterX = roomMinX + (i * windowSpacing);
            
            var result = map.Carve(
                new Vector3(windowCenterX - WindowWidth / 2, roomMaxY - 1, FloorZ + WindowSillHeight),
                new Vector3(windowCenterX + WindowWidth / 2, roomMaxY + WallThickness + 1, FloorZ + WindowSillHeight + WindowHeight),
                GlassMat
            );
            Console.WriteLine($"  Right window {i}: Carved {result.SolidsCarved}, created {result.SolidsCreated} pieces, {result.FillCount} glass");
        }
        
        Console.WriteLine($"  Solid count after windows: {map.Solids.Count}");
        
        // ============================================================
        // STEP 3: Add spawn door to front wall
        // ============================================================
        Console.WriteLine("\nAdding spawn door and front wall...");
        
        var doorPosition = new Vector3(roomMaxX, 0, FloorZ);
        
        var door = new SpawnDoor(Team.Red)
        {
            Size = SpawnDoorSize.Large,      // 192w x 128h
            FacingYaw = 0,                   // Facing +X (enemies approach from outside)
            RespawnRoomName = "respawnroom_red",
            FilterName = "filter_red_team",
            IncludeVisualizer = true,
            IncludeNoBuild = true,
            DoorSpeed = 500f
        };
        door.At(doorPosition);
        door.Build();
        door.AddToMap(map);
        
        // Get wall placement helper and build walls around door
        var walls = door.GetWallPlacement();
        var dim = door.Dimensions;
        
        float sideWallExtent = (RoomWidth - dim.OpeningWidth) / 2f;  // (512 - 192) / 2 = 160
        float aboveWallHeight = RoomHeight - dim.OpeningHeight;      // 384 - 128 = 256
        
        map.Solids.Add(walls.CreateLeftWall(WallThickness, sideWallExtent, RoomHeight, WallMat));
        map.Solids.Add(walls.CreateRightWall(WallThickness, sideWallExtent, RoomHeight, WallMat));
        map.Solids.Add(walls.CreateTopWall(WallThickness, aboveWallHeight, 0f, WallMat));
        
        Console.WriteLine($"  Door opening: {dim.OpeningWidth}w x {dim.OpeningHeight}h");
        Console.WriteLine($"  Side walls: {sideWallExtent} each, Above door: {aboveWallHeight}");
        
        // ============================================================
        // STEP 4: Add team filter (required for spawn door)
        // ============================================================
        var filterRed = new FilterActivatorTfteam
        {
            Targetname = "filter_red_team",
            TeamNum = Team.Red
        };
        map.Entities.Add(filterRed);
        
        // ============================================================
        // STEP 5: Add func_respawnroom (covers interior)
        // ============================================================
        var respawnRoom = new FuncRespawnroom
        {
            Targetname = "respawnroom_red",
            TeamNum = Team.Red
        };
        respawnRoom.Solids.Add(EntityBrush.CreateBox(
            new Vector3(roomMinX + 1, roomMinY + 1, FloorZ + 1),
            new Vector3(roomMaxX - 1, roomMaxY - 1, RoomHeight - 1),
            EntityBrush.Trigger));
        map.Entities.Add(respawnRoom);
        
        // ============================================================
        // STEP 6: Add spawn points (16 in a 4x4 grid)
        // Per TF2 guidelines: 8-16 units above floor, 32+ apart
        // ============================================================
        Console.WriteLine("\nAdding spawn points...");
        
        float spawnHeight = FloorZ + 12f;     // 12 units above floor
        float spawnSpacingX = 96f;            // 96 apart in depth
        float spawnSpacingY = 96f;            // 96 apart in width
        float startX = roomMinX + 128f;       // Start 128 from back wall
        float startY = -spawnSpacingY * 1.5f; // Center the 4 columns
        
        int spawnCount = 0;
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                var spawnPos = new Vector3(
                    startX + row * spawnSpacingX,
                    startY + col * spawnSpacingY,
                    spawnHeight);
                
                var spawn = new InfoPlayerTeamspawn
                {
                    TeamNum = Team.Red,
                    Angles = new Vector3(0, 0, 0)  // Face +X (toward door)
                };
                spawn.Origin = spawnPos;
                map.Entities.Add(spawn);
                spawnCount++;
            }
        }
        Console.WriteLine($"  Added {spawnCount} spawn points");
        
        // ============================================================
        // STEP 7: Add resupply cabinet with func_regenerate
        // ============================================================
        Console.WriteLine("Adding resupply cabinet...");
        
        float cabinetX = roomMinX + 32f;  // 32 units from back wall (sits flush)
        float cabinetY = 0f;              // Centered
        
        var cabinet = new PropDynamic
        {
            Targetname = "resupply_red",
            Origin = new Vector3(cabinetX, cabinetY, FloorZ),
            Angles = new Vector3(0, 0, 0),  // Face +X (into room)
            Model = "models/props_gameplay/resupply_locker.mdl",
            Solid = PropCollision.VPhysics,
            Skin = 1  // RED team
        };
        map.Entities.Add(cabinet);
        
        var regen = new FuncRegenerate
        {
            TeamNum = Team.Red,
            Associatedmodel = "resupply_red"
        };
        regen.Solids.Add(EntityBrush.CreateBox(
            new Vector3(cabinetX - 32f, cabinetY - 64f, FloorZ),
            new Vector3(cabinetX + 64f, cabinetY + 64f, FloorZ + 128f),
            EntityBrush.Trigger));
        map.Entities.Add(regen);
        
        // ============================================================
        // STEP 8: Add lighting
        // ============================================================
        map.Entities.Add(LightEnvironment.SkyHydro_01());
        
        // Interior light
        map.Entities.Add(new Light
        {
            Origin = new Vector3((roomMinX + roomMaxX) / 2f, 0, RoomHeight - 32f),
            LightColor = new SourceColor(255, 240, 220, 300)
        });
        
        // ============================================================
        // OUTPUT
        // ============================================================
        var vmf = map.ToVmf();
        var outputPath = Path.Combine(AppContext.BaseDirectory, "spawn_room_windows.vmf");
        File.WriteAllText(outputPath, vmf);
        
        Console.WriteLine($"\n=== Summary ===");
        Console.WriteLine($"Room dimensions: {RoomWidth}w x {RoomDepth}d x {RoomHeight}h");
        Console.WriteLine($"Windows: 6 total (3 per side wall), {WindowWidth}w x {WindowHeight}h");
        Console.WriteLine($"Spawn points: {spawnCount}");
        Console.WriteLine($"Final brush count: {map.Solids.Count}");
        Console.WriteLine($"Entity count: {map.Entities.Count}");
        Console.WriteLine($"\nWrote map to: {outputPath}");
        Console.WriteLine("\nOpen in Hammer to see the spawn room with carved glass windows!");
    }
    
    private static void CreateSkybox(Map map)
    {
        float size = 1500;
        float thick = 64;
        float floor = -256;
        float ceiling = 768;
        
        // Floor
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-size, -size, floor - thick),
            new Vector3(size, size, floor),
            SkyMat));
        
        // Ceiling
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-size, -size, ceiling),
            new Vector3(size, size, ceiling + thick),
            SkyMat));
        
        // Walls
        map.Solids.Add(Brush.CreateBox(new Vector3(-size - thick, -size, floor), new Vector3(-size, size, ceiling), SkyMat));
        map.Solids.Add(Brush.CreateBox(new Vector3(size, -size, floor), new Vector3(size + thick, size, ceiling), SkyMat));
        map.Solids.Add(Brush.CreateBox(new Vector3(-size, -size - thick, floor), new Vector3(size, -size, ceiling), SkyMat));
        map.Solids.Add(Brush.CreateBox(new Vector3(-size, size, floor), new Vector3(size, size + thick, ceiling), SkyMat));
        
        // Ground plane outside the spawn room (so you can see something through the windows)
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-size, -size, -32),
            new Vector3(size, size, 0),
            Mat.NATURE.Dirtground001));
    }
}
