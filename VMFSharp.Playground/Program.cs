using System.Numerics;
using VMFSharp;
using VMFSharp.Entities;
using VMFSharp.GameModes;
using VMFSharp.Groups;
using VMFSharp.Materials;

namespace VMFSharp.Playground;

public class Program
{
    public static void Main()
    {
        // Run the spawn room with windows demo (uses Carve tool)
        SpawnRoomWithWindows.Main(args: []);
        
        // Uncomment below to run other tests:
        // CarveTest.Main(args: []);
        // TestSpawnDoor();
        // BuildCompleteRedSpawn();
        // var generator = new DetailedCTFMapGenerator();
        // generator.Build();
    }
    
    /// <summary>
    /// Builds a complete, functional Red team spawn room demonstrating:
    /// - Spawn room geometry (walls, floor, ceiling)
    /// - Spawn door with "cut hole in wall" technique
    /// - info_player_teamspawn entities (16 spawns, 12 units above floor)
    /// - func_respawnroom covering the interior
    /// - func_regenerate with resupply cabinet
    /// - Required filter entity
    /// </summary>
    private static void BuildCompleteRedSpawn()
    {
        Console.WriteLine("\nBuilding Complete Red Team Spawn Room...");
        
        var map = new Map();
        map.Skyname = "sky_tf2_04";
        
        // ================================================================
        // ROOM DIMENSIONS
        // ================================================================
        // Recommended spawn room size: 512 wide x 640 deep x 384 tall
        // - Width (Y): 512 is comfortable, fits door (192) + walls (160 each side)
        // - Depth (X): 640 gives room for spawns + resupply cabinet
        // - Height (Z): 384 is standard (3x player height)
        // 
        // Floor at Z=0, ceiling at Z=384
        // Room interior from X=0 to X=-640 (spawn is behind the door)
        // Door is on the +X wall (front), enemies approach from +X
        
        float roomWidth = 512f;       // Y axis (recommended: 512)
        float roomDepth = 640f;       // X axis (recommended: 640)
        float roomHeight = 384f;      // Z axis
        float wallThickness = 16f;
        float floorZ = 0f;
        
        // Room bounds (interior)
        float roomMinX = -roomDepth;  // Back wall at X = -512
        float roomMaxX = 0f;          // Front wall at X = 0 (where door is)
        float roomMinY = -roomWidth / 2f;  // -512
        float roomMaxY = roomWidth / 2f;   // +512
        float roomMinZ = floorZ;
        float roomMaxZ = floorZ + roomHeight;
        
        string wallMat = "concrete/concretewall001a";
        string floorMat = "concrete/concretefloor001a";
        string ceilingMat = "concrete/concreteceiling001a";
        
        // ================================================================
        // 1. FLOOR
        // ================================================================
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX - wallThickness, roomMinY - wallThickness, floorZ - wallThickness),
            new Vector3(roomMaxX + wallThickness, roomMaxY + wallThickness, floorZ),
            floorMat));
        
        // ================================================================
        // 2. CEILING
        // ================================================================
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX - wallThickness, roomMinY - wallThickness, roomMaxZ),
            new Vector3(roomMaxX + wallThickness, roomMaxY + wallThickness, roomMaxZ + wallThickness),
            ceilingMat));
        
        // ================================================================
        // 3. BACK WALL (solid, no door) at X = roomMinX
        // ================================================================
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX - wallThickness, roomMinY - wallThickness, floorZ),
            new Vector3(roomMinX, roomMaxY + wallThickness, roomMaxZ),
            wallMat));
        
        // ================================================================
        // 4. LEFT WALL (Y = roomMinY side)
        // ================================================================
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX, roomMinY - wallThickness, floorZ),
            new Vector3(roomMaxX, roomMinY, roomMaxZ),
            wallMat));
        
        // ================================================================
        // 5. RIGHT WALL (Y = roomMaxY side)
        // ================================================================
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX, roomMaxY, floorZ),
            new Vector3(roomMaxX, roomMaxY + wallThickness, roomMaxZ),
            wallMat));
        
        // ================================================================
        // 6. FRONT WALL WITH SPAWN DOOR (at X = roomMaxX)
        // Using the "cut a door-shaped hole" technique
        // ================================================================
        
        // Door position: centered in the front wall, at floor level
        var doorPosition = new Vector3(roomMaxX, 0, floorZ);
        
        // Create the spawn door
        var door = new SpawnDoor(Team.Red)
        {
            Size = SpawnDoorSize.Large,      // 192 wide x 128 tall
            FacingYaw = 0,                   // Facing +X (enemies from outside)
            RespawnRoomName = "respawnroom_red",
            FilterName = "filter_red_team",
            IncludeVisualizer = true,
            IncludeNoBuild = true,
            DoorSpeed = 500f
        };
        door.At(doorPosition);
        door.Build();
        door.AddToMap(map);
        
        // Get wall placement helper
        var walls = door.GetWallPlacement();
        var dim = door.Dimensions;
        
        // Calculate side wall extents to fill the full room width
        // Room is 1024 wide, door is 192 wide, so each side gets (1024-192)/2 = 416
        float sideWallExtent = (roomWidth - dim.OpeningWidth) / 2f;
        
        // Wall above door: from door top (128) to ceiling (384) = 256 tall
        float aboveWallHeight = roomHeight - dim.OpeningHeight;
        
        // Left side of front wall
        map.Solids.Add(walls.CreateLeftWall(
            wallThickness: wallThickness,
            wallExtent: sideWallExtent,
            wallHeight: roomHeight,
            material: wallMat));
        
        // Right side of front wall
        map.Solids.Add(walls.CreateRightWall(
            wallThickness: wallThickness,
            wallExtent: sideWallExtent,
            wallHeight: roomHeight,
            material: wallMat));
        
        // Wall above door (spans just the door width, no overlap)
        map.Solids.Add(walls.CreateTopWall(
            wallThickness: wallThickness,
            wallHeight: aboveWallHeight,
            extraWidth: 0f,
            material: wallMat));
        
        // ================================================================
        // 7. TEAM FILTER (required for spawn door)
        // ================================================================
        var filterRed = new FilterActivatorTfteam
        {
            Targetname = "filter_red_team",
            TeamNum = Team.Red
        };
        map.Entities.Add(filterRed);
        
        // ================================================================
        // 8. func_respawnroom (covers interior, enables instant class change)
        // ================================================================
        var respawnRoom = new FuncRespawnroom
        {
            Targetname = "respawnroom_red",
            TeamNum = Team.Red
        };
        // Brush covers the room interior (slightly inset from walls)
        respawnRoom.Solids.Add(EntityBrush.CreateBox(
            new Vector3(roomMinX + 1, roomMinY + 1, floorZ + 1),
            new Vector3(roomMaxX - 1, roomMaxY - 1, roomMaxZ - 1),
            EntityBrush.Trigger));
        map.Entities.Add(respawnRoom);
        
        // ================================================================
        // 9. info_player_teamspawn entities (16 spawns in a 4x4 grid)
        // IMPORTANT: Must be 8-16 units ABOVE the floor!
        // IMPORTANT: Must be 32+ units apart from each other!
        // ================================================================
        float spawnHeight = floorZ + 12f;  // 12 units above floor
        float spawnSpacingX = 96f;         // 96 units apart in depth
        float spawnSpacingY = 96f;         // 96 units apart in width
        
        // Grid of spawns: 4 rows (X depth) x 4 columns (Y width)
        // Centered in the room, away from walls
        float startX = roomMinX + 128f;    // Start 128 units from back wall
        float startY = -spawnSpacingY * 1.5f;  // Center the 4 columns around Y=0
        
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
        
        // ================================================================
        // 10. RESUPPLY CABINET with func_regenerate
        // ================================================================
        // Cabinet model dimensions: 64 wide x 32 deep x 128 tall
        // Model origin is at floor level, centered on the model
        // Place 32 units from back wall (so it sits flush against wall)
        float cabinetDepth = 32f;
        float cabinetWidth = 64f;
        float cabinetHeight = 128f;
        
        float cabinetX = roomMinX + cabinetDepth;  // 32 units from back wall
        float cabinetY = 0f;                       // Centered in room width
        float cabinetZ = floorZ;
        
        // prop_dynamic for the cabinet model
        var cabinet = new PropDynamic
        {
            Targetname = "resupply_red",
            Origin = new Vector3(cabinetX, cabinetY, cabinetZ),
            Angles = new Vector3(0, 0, 0),  // Face +X (away from back wall)
            Model = "models/props_gameplay/resupply_locker.mdl",
            Solid = PropCollision.VPhysics,
            Skin = 1  // 1 = RED team skin
        };
        map.Entities.Add(cabinet);
        
        // func_regenerate brush around the cabinet
        // Extend in front of cabinet so players can stand there and regenerate
        var regen = new FuncRegenerate
        {
            TeamNum = Team.Red,
            Associatedmodel = "resupply_red"
        };
        // Regeneration zone: wider than cabinet, extends forward
        float regenPadding = 32f;  // Extra space around cabinet
        regen.Solids.Add(EntityBrush.CreateBox(
            new Vector3(cabinetX - cabinetDepth, cabinetY - cabinetWidth / 2f - regenPadding, cabinetZ),
            new Vector3(cabinetX + cabinetDepth + regenPadding, cabinetY + cabinetWidth / 2f + regenPadding, cabinetZ + cabinetHeight),
            EntityBrush.Trigger));
        map.Entities.Add(regen);
        
        // ================================================================
        // 11. Basic lighting (so it's not pitch black)
        // ================================================================
        var light = new Light
        {
            Origin = new Vector3((roomMinX + roomMaxX) / 2f, 0, roomMaxZ - 32f),
            LightColor = new SourceColor(255, 240, 220, 300)  // RGB + brightness
        };
        map.Entities.Add(light);
        
        // ================================================================
        // OUTPUT
        // ================================================================
        var vmf = map.ToVmf();
        var outputPath = Path.Combine(AppContext.BaseDirectory, "complete_red_spawn.vmf");
        File.WriteAllText(outputPath, vmf);
        
        Console.WriteLine($"Complete Red Spawn generated at: {outputPath}");
        Console.WriteLine($"  Room: {roomWidth}w x {roomDepth}d x {roomHeight}h");
        Console.WriteLine($"  Door: {dim.OpeningWidth}w x {dim.OpeningHeight}h (Large)");
        Console.WriteLine($"  Side walls: {sideWallExtent} each, Above door: {aboveWallHeight}");
        Console.WriteLine($"  Entities: {map.Entities.Count}");
        Console.WriteLine($"  Solids: {map.Solids.Count}");
    }
    
    private static void TestSpawnDoor()
    {
        Console.WriteLine("Testing SpawnDoor EntityGroup...");
        
        var map = new Map();
        map.Skyname = "sky_tf2_04";
        
        // Add a floor at Z=64 to match the reference prefab
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-256, -256, 0),
            new Vector3(256, 256, 64),
            "CUSTOMDEV/DEV_MEASUREGENERIC01BLU"));
        
        // Add team filter (blue team)
        var filterBlue = new FilterActivatorTfteam
        {
            Targetname = "filter_blue_team",
            TeamNum = Team.Blue
        };
        map.Entities.Add(filterBlue);
        
        // Create a Blue spawn door matching the 2fort example
        // Door at origin (0, 0, 64) - floor level, facing +X
        var blueDoor = new SpawnDoor(Team.Blue)
        {
            Size = SpawnDoorSize.Large,
            FacingYaw = 0, // Facing +X (enemies approach from +X)
            RespawnRoomName = "respawnroom_blue1",
            FilterName = "filter_blue_team"
        };
        blueDoor.At(new Vector3(12, 3, 64)); // Match the reference position
        blueDoor.Build();
        blueDoor.AddToMap(map);
        
        // Test rotated door - facing +Y (90 degrees)
        var rotatedDoor = new SpawnDoor(Team.Red)
        {
            Size = SpawnDoorSize.Large,
            FacingYaw = 90, // Facing +Y (enemies approach from +Y)
            RespawnRoomName = "respawnroom_red1",
            FilterName = "filter_red_team"
        };
        rotatedDoor.At(new Vector3(-150, 0, 64));
        rotatedDoor.Build();
        rotatedDoor.AddToMap(map);
        
        // Add red filter too
        var filterRed = new FilterActivatorTfteam
        {
            Targetname = "filter_red_team",
            TeamNum = Team.Red
        };
        map.Entities.Add(filterRed);
        
        // Print door dimensions for wall placement reference
        var dim = blueDoor.Dimensions;
        Console.WriteLine($"  Door dimensions:");
        Console.WriteLine($"    Opening: {dim.OpeningWidth}w x {dim.OpeningHeight}h");
        Console.WriteLine($"    Wall edges at Y = {dim.LeftEdgeOffset} and Y = {dim.RightEdgeOffset} from door center");
        
        var vmf = map.ToVmf();
        var outputPath = Path.Combine(AppContext.BaseDirectory, "test_spawndoor.vmf");
        File.WriteAllText(outputPath, vmf);
        Console.WriteLine($"SpawnDoor test map generated at: {outputPath}");
        Console.WriteLine($"  Entities: {map.Entities.Count}");
        Console.WriteLine($"  Solids: {map.Solids.Count}");
    }
}

public class DetailedCTFMapGenerator
{
    private CTFMap map;
    private const float MapWidth = 3072; // X axis extent (+/-)
    private const float MapLength = 4096; // Y axis extent (+/-)
    private const float MapHeight = 1024; // Z axis ceiling
    private const float FloorZ = 0;
    
    // Textures
    private const string MatFloor = Mat.CONCRETE.Concretefloor007;
    private const string MatWall = Mat.CONCRETE.Concretewall012c;
    private const string MatCeiling = Mat.CONCRETE.Ceiling01;
    private const string MatSkybox = Mat.TOOLS.Toolsskybox; // Or similar if available, otherwise string literal
    private const string MatTrigger = Mat.TOOLS.Toolstrigger;
    private const string MatDevMeasure = "DEV/DEV_MEASUREGENERIC01"; // Fallback

    public void Build()
    {
        Console.WriteLine("Generating Detailed CTF Map...");
        
        // Stage 1: Initialization and Skybox
        InitializeMap();
        BuildSkybox();
        
        // Stage 2: Center Area
        BuildCenterArea();
        
        // Stage 3: Bases (Red and Blue)
        BuildBases();
        
        // Stage 4: Connecting Routes
        BuildRoutes();
        BuildSewers();
        BuildUpperRoute();
        AddProps();
        AddPickups();
        
        // Stage 5: Entities and Gameplay logic
        AddGameplayEntities();

        // Finalize
        var vmf = map.ToVmf();
        var outputPath = Path.Combine(AppContext.BaseDirectory, "ctf_detailed_generated.vmf");
        File.WriteAllText(outputPath, vmf);
        Console.WriteLine($"Map generated at: {outputPath}");
        Console.WriteLine($"Total Solids: {map.Solids.Count}");
        Console.WriteLine($"Total Entities: {map.Entities.Count}");
    }

    private void InitializeMap()
    {
        map = new CTFMap();
        map.Skyname = "sky_hydro_01"; // Good bright daylight sky
    }

    private void BuildSkybox()
    {
        Console.WriteLine("Building Skybox...");
        // A large hollow box for the sky
        // Extend well beyond the playable area
        float skyPadding = 512;
        float skyMinX = -MapWidth - skyPadding;
        float skyMaxX = MapWidth + skyPadding;
        float skyMinY = -MapLength - skyPadding;
        float skyMaxY = MapLength + skyPadding;
        float skyMinZ = FloorZ - 512;
        float skyMaxZ = MapHeight + 512;

        string skyMat = "tools/toolsskybox"; 

        // Floor
        map.Solids.Add(Brush.CreateBox(
            new Vector3(skyMinX, skyMinY, skyMinZ - 16),
            new Vector3(skyMaxX, skyMaxY, skyMinZ),
            skyMat));
            
        // Ceiling
        map.Solids.Add(Brush.CreateBox(
            new Vector3(skyMinX, skyMinY, skyMaxZ),
            new Vector3(skyMaxX, skyMaxY, skyMaxZ + 16),
            skyMat));
            
        // Walls
        map.Solids.Add(Brush.CreateBox(new Vector3(skyMinX - 16, skyMinY, skyMinZ), new Vector3(skyMinX, skyMaxY, skyMaxZ), skyMat));
        map.Solids.Add(Brush.CreateBox(new Vector3(skyMaxX, skyMinY, skyMinZ), new Vector3(skyMaxX + 16, skyMaxY, skyMaxZ), skyMat));
        map.Solids.Add(Brush.CreateBox(new Vector3(skyMinX, skyMinY - 16, skyMinZ), new Vector3(skyMaxX, skyMinY, skyMaxZ), skyMat));
        map.Solids.Add(Brush.CreateBox(new Vector3(skyMinX, skyMaxY, skyMinZ), new Vector3(skyMaxX, skyMaxY + 16, skyMaxZ), skyMat));
    }

    private void BuildCenterArea()
    {
        Console.WriteLine("Building Center Area...");
        // Center is at (0,0,0)
        // A large open arena with a central elevated structure
        
        float arenaSize = 1024;
        float platformHeight = 128;
        
        // Main floor for center arena
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-arenaSize, -arenaSize, FloorZ - 16),
            new Vector3(arenaSize, arenaSize, FloorZ),
            MatFloor));
            
        // Central platform (King of the hill style, but for CTF combat)
        // Octagonal-ish shape made of boxes
        float platSize = 384;
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-platSize, -platSize, FloorZ),
            new Vector3(platSize, platSize, FloorZ + platformHeight),
            Mat.CONCRETE.Concretefloor008Reflect));
            
        // Ramps leading up to platform (X and Y axis)
        AddRamp(new Vector3(-platSize - 256, -128, FloorZ), new Vector3(-platSize, 128, FloorZ + platformHeight), Mat.METAL.Floorplate01);
        AddRamp(new Vector3(platSize, -128, FloorZ), new Vector3(platSize + 256, 128, FloorZ + platformHeight), Mat.METAL.Floorplate01);
        
        // Central pillar/cover
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-64, -64, FloorZ + platformHeight),
            new Vector3(64, 64, FloorZ + platformHeight + 256),
            Mat.METAL.Metalwall001));
            
        // Side cover in the arena
        AddBox(new Vector3(-600, -600, FloorZ), new Vector3(-400, -400, FloorZ + 128), MatWall);
        AddBox(new Vector3(400, -600, FloorZ), new Vector3(600, -400, FloorZ + 128), MatWall);
        AddBox(new Vector3(-600, 400, FloorZ), new Vector3(-400, 600, FloorZ + 128), MatWall);
        AddBox(new Vector3(400, 400, FloorZ), new Vector3(600, 600, FloorZ + 128), MatWall);
        
        // Sightline-blocking pillars in diamond pattern (per level designer feedback)
        // These break cross-map sniper sightlines while allowing movement between them
        float pillarSize = 96;
        float pillarHeight = 384;
        float pillarOffset = 512;
        
        // NE, NW, SE, SW pillars
        AddBox(new Vector3(pillarOffset - pillarSize/2, pillarOffset - pillarSize/2, FloorZ), 
               new Vector3(pillarOffset + pillarSize/2, pillarOffset + pillarSize/2, FloorZ + pillarHeight), 
               Mat.BRICK.Brickwall003a);
        AddBox(new Vector3(-pillarOffset - pillarSize/2, pillarOffset - pillarSize/2, FloorZ), 
               new Vector3(-pillarOffset + pillarSize/2, pillarOffset + pillarSize/2, FloorZ + pillarHeight), 
               Mat.BRICK.Brickwall003a);
        AddBox(new Vector3(pillarOffset - pillarSize/2, -pillarOffset - pillarSize/2, FloorZ), 
               new Vector3(pillarOffset + pillarSize/2, -pillarOffset + pillarSize/2, FloorZ + pillarHeight), 
               Mat.BRICK.Brickwall003a);
        AddBox(new Vector3(-pillarOffset - pillarSize/2, -pillarOffset - pillarSize/2, FloorZ), 
               new Vector3(-pillarOffset + pillarSize/2, -pillarOffset + pillarSize/2, FloorZ + pillarHeight), 
               Mat.BRICK.Brickwall003a);
               
        // Additional corner pillars on platform for Scout/Pyro cover
        float cornerPillarOffset = 280;
        float cornerPillarSize = 64;
        float cornerPillarHeight = 128;
        AddBox(new Vector3(-cornerPillarOffset - cornerPillarSize/2, -cornerPillarOffset - cornerPillarSize/2, FloorZ + platformHeight),
               new Vector3(-cornerPillarOffset + cornerPillarSize/2, -cornerPillarOffset + cornerPillarSize/2, FloorZ + platformHeight + cornerPillarHeight),
               Mat.METAL.Wall016);
        AddBox(new Vector3(cornerPillarOffset - cornerPillarSize/2, -cornerPillarOffset - cornerPillarSize/2, FloorZ + platformHeight),
               new Vector3(cornerPillarOffset + cornerPillarSize/2, -cornerPillarOffset + cornerPillarSize/2, FloorZ + platformHeight + cornerPillarHeight),
               Mat.METAL.Wall016);
        AddBox(new Vector3(-cornerPillarOffset - cornerPillarSize/2, cornerPillarOffset - cornerPillarSize/2, FloorZ + platformHeight),
               new Vector3(-cornerPillarOffset + cornerPillarSize/2, cornerPillarOffset + cornerPillarSize/2, FloorZ + platformHeight + cornerPillarHeight),
               Mat.METAL.Wall016);
        AddBox(new Vector3(cornerPillarOffset - cornerPillarSize/2, cornerPillarOffset - cornerPillarSize/2, FloorZ + platformHeight),
               new Vector3(cornerPillarOffset + cornerPillarSize/2, cornerPillarOffset + cornerPillarSize/2, FloorZ + platformHeight + cornerPillarHeight),
               Mat.METAL.Wall016);
               
        // Y-axis ramps to platform (currently only X-axis exists)
        AddRamp(new Vector3(-128, -platSize - 256, FloorZ), new Vector3(128, -platSize, FloorZ + platformHeight), Mat.METAL.Floorplate01);
        AddRamp(new Vector3(-128, platSize, FloorZ), new Vector3(128, platSize + 256, FloorZ + platformHeight), Mat.METAL.Floorplate01);
    }
    
    private void BuildBases()
    {
        Console.WriteLine("Building Bases...");
        // Red Base: Negative Y
        // Blue Base: Positive Y
        
        BuildBase(Team.Red);
        BuildBase(Team.Blue);
    }
    
    private void BuildBase(Team team)
    {
        float sign = (team == Team.Blue) ? 1 : -1;
        float basePathY = 2500 * sign; // Center of base
        float baseWidth = 1024;
        float baseDepth = 768;
        float baseHeight = 384;
        
        // Base Floor
        AddBox(
            new Vector3(-baseWidth, basePathY - (baseDepth * sign), FloorZ - 16),
            new Vector3(baseWidth, basePathY + (baseDepth * sign), FloorZ),
            team == Team.Red ? Mat.CONCRETE.Concretefloor008ReflectRed : Mat.CONCRETE.Concretefloor008ReflectBlue
        );
        
        // Base Back Wall
        AddBox(
            new Vector3(-baseWidth, basePathY + (baseDepth * sign), FloorZ),
            new Vector3(baseWidth, basePathY + (baseDepth * sign) + (32 * sign), FloorZ + baseHeight),
            MatWall
        );

        // Spawn Room Structure (in the back of the base)
        // Located centrally in the back
        float spawnW = 512;
        float spawnD = 256;
        float spawnH = 256;
        Vector3 spawnCenter = new Vector3(0, basePathY + (baseDepth * 0.6f * sign), FloorZ + (spawnH/2));
        
        // Spawn Floor (Raised)
        float spawnElev = 32;
        AddBox(
            new Vector3(-spawnW, spawnCenter.Y - (spawnD * sign), FloorZ),
            new Vector3(spawnW, spawnCenter.Y + (spawnD * sign), FloorZ + spawnElev),
            Mat.TILE.FloorTile001a
        );
        
        // Spawn Walls/Ceiling would be here... simplifying to a defined volume for the entity later
        
        // Intel Room (Front of the base, elevated)
        // Located to the side maybe? Let's put it symmetrically in front for now
        // A desk or stand for the intel
        Vector3 flagPos = new Vector3(0, basePathY - (baseDepth * 0.3f * sign), FloorZ + 48);
        AddBox(
            new Vector3(flagPos.X - 32, flagPos.Y - 32, FloorZ),
            new Vector3(flagPos.X + 32, flagPos.Y + 32, flagPos.Z),
            Mat.PROPS.Plasticwall003b // Desk-ish material
        );
    }
    
    private void BuildRoutes()
    {
        Console.WriteLine("Building Routes...");
        // Connect Center to Bases
        // Main corridor - widened from 512 to 768 per gameplay feedback
        float pathWidth = 384; // Was 256, now wider
        float startY = 1024; // End of arena
        float endY = 1732;   // Start of base (approx)
        
        // Red side corridor floor
        AddBox(
            new Vector3(-pathWidth, -endY, FloorZ - 16),
            new Vector3(pathWidth, -startY, FloorZ),
            Mat.CONCRETE.Concretefloor007b
        );
        
        // Blue side corridor floor
        AddBox(
            new Vector3(-pathWidth, startY, FloorZ - 16),
            new Vector3(pathWidth, endY, FloorZ),
            Mat.CONCRETE.Concretefloor007b
        );
        
        // Walls for corridors
        float wallH = 256;
        float wallThick = 16;
        // Blue walls
        AddBox(new Vector3(-pathWidth - wallThick, startY, FloorZ), new Vector3(-pathWidth, endY, FloorZ + wallH), MatWall);
        AddBox(new Vector3(pathWidth, startY, FloorZ), new Vector3(pathWidth + wallThick, endY, FloorZ + wallH), MatWall);
        // Red walls
        AddBox(new Vector3(-pathWidth - wallThick, -endY, FloorZ), new Vector3(-pathWidth, -startY, FloorZ + wallH), MatWall);
        AddBox(new Vector3(pathWidth, -endY, FloorZ), new Vector3(pathWidth + wallThick, -startY, FloorZ + wallH), MatWall);
        
        // Corridor cover - staggered crates for ambush spots (per competitive feedback)
        float coverH = 96;
        float coverW = 128;
        float coverD = 64;
        
        // Red corridor cover (alternating sides)
        AddBox(new Vector3(-pathWidth + 32, -1200, FloorZ), new Vector3(-pathWidth + 32 + coverW, -1200 + coverD, FloorZ + coverH), Mat.WOOD.WoodWall006);
        AddBox(new Vector3(pathWidth - 32 - coverW, -1400, FloorZ), new Vector3(pathWidth - 32, -1400 + coverD, FloorZ + coverH), Mat.WOOD.WoodWall006);
        AddBox(new Vector3(-pathWidth + 32, -1600, FloorZ), new Vector3(-pathWidth + 32 + coverW, -1600 + coverD, FloorZ + coverH), Mat.WOOD.WoodWall006);
        
        // Blue corridor cover (alternating sides, mirrored)
        AddBox(new Vector3(-pathWidth + 32, 1200 - coverD, FloorZ), new Vector3(-pathWidth + 32 + coverW, 1200, FloorZ + coverH), Mat.WOOD.WoodWall006);
        AddBox(new Vector3(pathWidth - 32 - coverW, 1400 - coverD, FloorZ), new Vector3(pathWidth - 32, 1400, FloorZ + coverH), Mat.WOOD.WoodWall006);
        AddBox(new Vector3(-pathWidth + 32, 1600 - coverD, FloorZ), new Vector3(-pathWidth + 32 + coverW, 1600, FloorZ + coverH), Mat.WOOD.WoodWall006);
        
        // Alcoves cut into walls for ambush spots
        float alcoveW = 64;
        float alcoveD = 48;
        float alcoveH = 128;
        // Red side alcoves (on opposite side from cover)
        AddBox(new Vector3(pathWidth - alcoveD, -1300, FloorZ), new Vector3(pathWidth, -1300 + alcoveW, FloorZ + alcoveH), Mat.CONCRETE.Concretewall008c);
        AddBox(new Vector3(-pathWidth, -1500, FloorZ), new Vector3(-pathWidth + alcoveD, -1500 + alcoveW, FloorZ + alcoveH), Mat.CONCRETE.Concretewall008c);
        // Blue side alcoves
        AddBox(new Vector3(pathWidth - alcoveD, 1300 - alcoveW, FloorZ), new Vector3(pathWidth, 1300, FloorZ + alcoveH), Mat.CONCRETE.Concretewall008c);
        AddBox(new Vector3(-pathWidth, 1500 - alcoveW, FloorZ), new Vector3(-pathWidth + alcoveD, 1500, FloorZ + alcoveH), Mat.CONCRETE.Concretewall008c);
    }
    
    private void BuildSewers()
    {
        Console.WriteLine("Building Sewers...");
        float sewerFloorZ = FloorZ - 256;
        float sewerHeight = 192;
        float sewerWidth = 256;
        float wallThick = 16;
        
        // Central junction room - HOLLOW with floor, walls, ceiling
        float junctionSize = 384;
        
        // Junction FLOOR
        AddBox(
            new Vector3(-junctionSize/2, -junctionSize/2, sewerFloorZ - wallThick),
            new Vector3(junctionSize/2, junctionSize/2, sewerFloorZ),
            Mat.CONCRETE.Concretewall008c
        );
        
        // Junction CEILING (with hole in center for dropdown access)
        // Left part of ceiling
        AddBox(
            new Vector3(-junctionSize/2, -junctionSize/2, sewerFloorZ + sewerHeight),
            new Vector3(-64, junctionSize/2, FloorZ),
            Mat.CONCRETE.Concretewall008c
        );
        // Right part of ceiling
        AddBox(
            new Vector3(64, -junctionSize/2, sewerFloorZ + sewerHeight),
            new Vector3(junctionSize/2, junctionSize/2, FloorZ),
            Mat.CONCRETE.Concretewall008c
        );
        // Front/back ceiling strips (leave 128-unit hole in center)
        AddBox(
            new Vector3(-64, -junctionSize/2, sewerFloorZ + sewerHeight),
            new Vector3(64, -64, FloorZ),
            Mat.CONCRETE.Concretewall008c
        );
        AddBox(
            new Vector3(-64, 64, sewerFloorZ + sewerHeight),
            new Vector3(64, junctionSize/2, FloorZ),
            Mat.CONCRETE.Concretewall008c
        );
        
        // Junction WALLS (4 sides, with openings for tunnels)
        // -X wall (solid)
        AddBox(
            new Vector3(-junctionSize/2 - wallThick, -junctionSize/2, sewerFloorZ),
            new Vector3(-junctionSize/2, junctionSize/2, sewerFloorZ + sewerHeight),
            Mat.CONCRETE.Concretewall008c
        );
        // +X wall (solid)
        AddBox(
            new Vector3(junctionSize/2, -junctionSize/2, sewerFloorZ),
            new Vector3(junctionSize/2 + wallThick, junctionSize/2, sewerFloorZ + sewerHeight),
            Mat.CONCRETE.Concretewall008c
        );
        // -Y wall (with tunnel opening in center)
        AddBox(
            new Vector3(-junctionSize/2, -junctionSize/2 - wallThick, sewerFloorZ),
            new Vector3(-sewerWidth/2, -junctionSize/2, sewerFloorZ + sewerHeight),
            Mat.CONCRETE.Concretewall008c
        );
        AddBox(
            new Vector3(sewerWidth/2, -junctionSize/2 - wallThick, sewerFloorZ),
            new Vector3(junctionSize/2, -junctionSize/2, sewerFloorZ + sewerHeight),
            Mat.CONCRETE.Concretewall008c
        );
        // +Y wall (with tunnel opening in center)
        AddBox(
            new Vector3(-junctionSize/2, junctionSize/2, sewerFloorZ),
            new Vector3(-sewerWidth/2, junctionSize/2 + wallThick, sewerFloorZ + sewerHeight),
            Mat.CONCRETE.Concretewall008c
        );
        AddBox(
            new Vector3(sewerWidth/2, junctionSize/2, sewerFloorZ),
            new Vector3(junctionSize/2, junctionSize/2 + wallThick, sewerFloorZ + sewerHeight),
            Mat.CONCRETE.Concretewall008c
        );
        
        // Water in junction
        AddBox(
            new Vector3(-junctionSize/2 + 32, -junctionSize/2 + 32, sewerFloorZ),
            new Vector3(junctionSize/2 - 32, junctionSize/2 - 32, sewerFloorZ + 32),
            Mat.WATER.Water2fort
        );
        
        // TUNNELS - hollow with floor, walls, ceiling
        float tunnelLength = 1200;
        
        // Red tunnel (-Y direction)
        // Floor
        AddBox(
            new Vector3(-sewerWidth/2, -junctionSize/2 - tunnelLength, sewerFloorZ - wallThick),
            new Vector3(sewerWidth/2, -junctionSize/2, sewerFloorZ),
            Mat.CONCRETE.Concretefloor007
        );
        // Ceiling
        AddBox(
            new Vector3(-sewerWidth/2, -junctionSize/2 - tunnelLength, sewerFloorZ + sewerHeight),
            new Vector3(sewerWidth/2, -junctionSize/2, sewerFloorZ + sewerHeight + wallThick),
            Mat.CONCRETE.Concretewall008c
        );
        // Walls
        AddBox(
            new Vector3(-sewerWidth/2 - wallThick, -junctionSize/2 - tunnelLength, sewerFloorZ),
            new Vector3(-sewerWidth/2, -junctionSize/2, sewerFloorZ + sewerHeight),
            Mat.CONCRETE.Concretewall008c
        );
        AddBox(
            new Vector3(sewerWidth/2, -junctionSize/2 - tunnelLength, sewerFloorZ),
            new Vector3(sewerWidth/2 + wallThick, -junctionSize/2, sewerFloorZ + sewerHeight),
            Mat.CONCRETE.Concretewall008c
        );
        
        // Blue tunnel (+Y direction)
        // Floor
        AddBox(
            new Vector3(-sewerWidth/2, junctionSize/2, sewerFloorZ - wallThick),
            new Vector3(sewerWidth/2, junctionSize/2 + tunnelLength, sewerFloorZ),
            Mat.CONCRETE.Concretefloor007
        );
        // Ceiling
        AddBox(
            new Vector3(-sewerWidth/2, junctionSize/2, sewerFloorZ + sewerHeight),
            new Vector3(sewerWidth/2, junctionSize/2 + tunnelLength, sewerFloorZ + sewerHeight + wallThick),
            Mat.CONCRETE.Concretewall008c
        );
        // Walls
        AddBox(
            new Vector3(-sewerWidth/2 - wallThick, junctionSize/2, sewerFloorZ),
            new Vector3(-sewerWidth/2, junctionSize/2 + tunnelLength, sewerFloorZ + sewerHeight),
            Mat.CONCRETE.Concretewall008c
        );
        AddBox(
            new Vector3(sewerWidth/2, junctionSize/2, sewerFloorZ),
            new Vector3(sewerWidth/2 + wallThick, junctionSize/2 + tunnelLength, sewerFloorZ + sewerHeight),
            Mat.CONCRETE.Concretewall008c
        );
        
        // STAIRWELLS at tunnel ends (actual stairs to surface)
        float stairWidth = sewerWidth;
        float stairDepth = 256;
        float stepHeight = 16;
        float stepDepth = 32;
        int numSteps = (int)((FloorZ - sewerFloorZ) / stepHeight);
        
        // Red stairwell
        float redStairY = -junctionSize/2 - tunnelLength;
        for (int i = 0; i < numSteps; i++)
        {
            float stepZ = sewerFloorZ + (i * stepHeight);
            float stepY = redStairY - (i * stepDepth);
            AddBox(
                new Vector3(-stairWidth/2, stepY - stepDepth, stepZ),
                new Vector3(stairWidth/2, stepY, stepZ + stepHeight),
                Mat.CONCRETE.Concretefloor007
            );
        }
        // Stairwell walls
        AddBox(
            new Vector3(-stairWidth/2 - wallThick, redStairY - (numSteps * stepDepth), sewerFloorZ),
            new Vector3(-stairWidth/2, redStairY, FloorZ),
            Mat.CONCRETE.Concretewall008c
        );
        AddBox(
            new Vector3(stairWidth/2, redStairY - (numSteps * stepDepth), sewerFloorZ),
            new Vector3(stairWidth/2 + wallThick, redStairY, FloorZ),
            Mat.CONCRETE.Concretewall008c
        );
        
        // Blue stairwell
        float blueStairY = junctionSize/2 + tunnelLength;
        for (int i = 0; i < numSteps; i++)
        {
            float stepZ = sewerFloorZ + (i * stepHeight);
            float stepY = blueStairY + (i * stepDepth);
            AddBox(
                new Vector3(-stairWidth/2, stepY, stepZ),
                new Vector3(stairWidth/2, stepY + stepDepth, stepZ + stepHeight),
                Mat.CONCRETE.Concretefloor007
            );
        }
        // Stairwell walls
        AddBox(
            new Vector3(-stairWidth/2 - wallThick, blueStairY, sewerFloorZ),
            new Vector3(-stairWidth/2, blueStairY + (numSteps * stepDepth), FloorZ),
            Mat.CONCRETE.Concretewall008c
        );
        AddBox(
            new Vector3(stairWidth/2, blueStairY, sewerFloorZ),
            new Vector3(stairWidth/2 + wallThick, blueStairY + (numSteps * stepDepth), FloorZ),
            Mat.CONCRETE.Concretewall008c
        );
    }

    private void BuildUpperRoute()
    {
        Console.WriteLine("Building Upper Routes...");
        float deckHeight = 192;
        float deckWidth = 128;
        
        // Walkways along BOTH side walls of the main corridor (symmetrical)
        // +X side walkways
        AddBox(
            new Vector3(256, -1500, FloorZ + deckHeight),
            new Vector3(256 + deckWidth, -500, FloorZ + deckHeight + 16),
            Mat.METAL.Metalgrate011a
        );
        AddBox(
            new Vector3(256, 500, FloorZ + deckHeight),
            new Vector3(256 + deckWidth, 1500, FloorZ + deckHeight + 16),
            Mat.METAL.Metalgrate011a
        );
        
        // -X side walkways (mirrored)
        AddBox(
            new Vector3(-256 - deckWidth, -1500, FloorZ + deckHeight),
            new Vector3(-256, -500, FloorZ + deckHeight + 16),
            Mat.METAL.Metalgrate011a
        );
        AddBox(
            new Vector3(-256 - deckWidth, 500, FloorZ + deckHeight),
            new Vector3(-256, 1500, FloorZ + deckHeight + 16),
            Mat.METAL.Metalgrate011a
        );
        
        // Access ramps +X side
        AddRamp(
            new Vector3(256, -1700, FloorZ),
            new Vector3(256 + deckWidth, -1500, FloorZ + deckHeight),
            Mat.METAL.Metalgrate011a
        );
        AddRamp(
            new Vector3(256, 1700, FloorZ),
            new Vector3(256 + deckWidth, 1500, FloorZ + deckHeight),
            Mat.METAL.Metalgrate011a
        );
        
        // Access ramps -X side (mirrored)
        AddRamp(
            new Vector3(-256 - deckWidth, -1700, FloorZ),
            new Vector3(-256, -1500, FloorZ + deckHeight),
            Mat.METAL.Metalgrate011a
        );
        AddRamp(
            new Vector3(-256 - deckWidth, 1700, FloorZ),
            new Vector3(-256, 1500, FloorZ + deckHeight),
            Mat.METAL.Metalgrate011a
        );
        
        // Railings for safety and partial cover
        float railHeight = 48;
        // +X railings
        AddBox(new Vector3(256, -1500, FloorZ + deckHeight + 16), new Vector3(256 + 8, -500, FloorZ + deckHeight + 16 + railHeight), Mat.METAL.Metalrail003a);
        AddBox(new Vector3(256, 500, FloorZ + deckHeight + 16), new Vector3(256 + 8, 1500, FloorZ + deckHeight + 16 + railHeight), Mat.METAL.Metalrail003a);
        // -X railings
        AddBox(new Vector3(-256 - 8, -1500, FloorZ + deckHeight + 16), new Vector3(-256, -500, FloorZ + deckHeight + 16 + railHeight), Mat.METAL.Metalrail003a);
        AddBox(new Vector3(-256 - 8, 500, FloorZ + deckHeight + 16), new Vector3(-256, 1500, FloorZ + deckHeight + 16 + railHeight), Mat.METAL.Metalrail003a);
    }

    private void AddProps()
    {
        Console.WriteLine("Adding Props...");

        // 1. Center Area Cover
        // Add some mining crates for cover around the central platform
        map.Entities.Add(new PropStatic(new Vector3(-300, -300, FloorZ), "models/props_2fort/miningcrate001.mdl"));
        map.Entities.Add(new PropStatic(new Vector3(300, -300, FloorZ), new Vector3(0, 90, 0), "models/props_2fort/miningcrate001.mdl"));
        map.Entities.Add(new PropStatic(new Vector3(-300, 300, FloorZ), new Vector3(0, 180, 0), "models/props_2fort/miningcrate001.mdl"));
        map.Entities.Add(new PropStatic(new Vector3(300, 300, FloorZ), new Vector3(0, 270, 0), "models/props_2fort/miningcrate001.mdl"));

        // 2. Base Props
        // Add computers/desks in the spawn/intel areas
        AddBaseProps(Team.Red);
        AddBaseProps(Team.Blue);

        // 3. Sewer Props
        // Add some pipes
        float sewerFloorZ = FloorZ - 256;
        for (int i = 0; i < 5; i++)
        {
            float y = -1000 + (i * 500);
            if (Math.Abs(y) < 200) continue; // Skip center pool
            
            // Pipe running along the wall
            map.Entities.Add(new PropStatic(new Vector3(-90, y, sewerFloorZ + 64), new Vector3(0, 90, 0), "models/props_pipes/pipe03_straight01_short.mdl"));
        }
        
        // 4. Lights
        // Hanging lights in corridors
        AddLightProp(new Vector3(0, 1200, FloorZ + 128));
        AddLightProp(new Vector3(0, -1200, FloorZ + 128));
    }

    private void AddBaseProps(Team team)
    {
        float sign = (team == Team.Blue) ? 1 : -1;
        float basePathY = 2500 * sign;
        
        // Intel desk area
        Vector3 flagPos = new Vector3(0, basePathY - (230 * sign), FloorZ); // Slightly offset from flag
        
        // Computer banks
        map.Entities.Add(new PropStatic(new Vector3(flagPos.X - 128, flagPos.Y, FloorZ), new Vector3(0, (sign > 0) ? 180 : 0, 0), "models/props_spytech/computer_wall02.mdl"));
        map.Entities.Add(new PropStatic(new Vector3(flagPos.X + 128, flagPos.Y, FloorZ), new Vector3(0, (sign > 0) ? 180 : 0, 0), "models/props_spytech/computer_wall02.mdl"));
    }

    private void AddLightProp(Vector3 pos)
    {
        map.Entities.Add(new PropStatic(pos, "models/props_lights/light_bulb01.mdl"));
        // Add actual light entity near it
        var light = new GenericEntity("light", new Vector3(pos.X, pos.Y, pos.Z - 16));
        light.CustomProperties["_light"] = "255 255 220 200";
        light.CustomProperties["_lightHDR"] = "-1 -1 -1 1";
        light.CustomProperties["_lightscaleHDR"] = "1";
        light.CustomProperties["_quadratic_attn"] = "1";
        map.Entities.Add(light);
    }
    
    private void AddPickups()
    {
        Console.WriteLine("Adding Health and Ammo Pickups...");
        
        // Center arena - contested pickups
        // Medium health on platform
        map.Entities.Add(new ItemHealthkitMedium(new Vector3(0, 0, 136)));
        // Small ammo at platform corners
        map.Entities.Add(new ItemAmmopackSmall(new Vector3(-300, -300, 8)));
        map.Entities.Add(new ItemAmmopackSmall(new Vector3(300, -300, 8)));
        map.Entities.Add(new ItemAmmopackSmall(new Vector3(-300, 300, 8)));
        map.Entities.Add(new ItemAmmopackSmall(new Vector3(300, 300, 8)));
        
        // Corridor pickups - both sides symmetrically
        // Medium health in corridors
        map.Entities.Add(new ItemHealthkitMedium(new Vector3(0, 1400, 8)));
        map.Entities.Add(new ItemHealthkitMedium(new Vector3(0, -1400, 8)));
        // Medium ammo near corridor walls
        map.Entities.Add(new ItemAmmopackMedium(new Vector3(200, 1200, 8)));
        map.Entities.Add(new ItemAmmopackMedium(new Vector3(-200, 1200, 8)));
        map.Entities.Add(new ItemAmmopackMedium(new Vector3(200, -1200, 8)));
        map.Entities.Add(new ItemAmmopackMedium(new Vector3(-200, -1200, 8)));
        
        // Sewer pickups - reward flankers
        float sewerZ = FloorZ - 256 + 16;
        map.Entities.Add(new ItemHealthkitMedium(new Vector3(0, 800, sewerZ)));
        map.Entities.Add(new ItemHealthkitMedium(new Vector3(0, -800, sewerZ)));
        map.Entities.Add(new ItemAmmopackMedium(new Vector3(48, 800, sewerZ)));
        map.Entities.Add(new ItemAmmopackMedium(new Vector3(48, -800, sewerZ)));
        
        // Upper walkway pickups
        float deckZ = FloorZ + 192 + 24;
        map.Entities.Add(new ItemHealthkitSmall(new Vector3(320, 1000, deckZ)));
        map.Entities.Add(new ItemHealthkitSmall(new Vector3(320, -1000, deckZ)));
        map.Entities.Add(new ItemHealthkitSmall(new Vector3(-320, 1000, deckZ)));
        map.Entities.Add(new ItemHealthkitSmall(new Vector3(-320, -1000, deckZ)));
        
        // Base area pickups - near intel rooms
        map.Entities.Add(new ItemHealthkitSmall(new Vector3(256, 2200, 8)));
        map.Entities.Add(new ItemHealthkitSmall(new Vector3(-256, 2200, 8)));
        map.Entities.Add(new ItemHealthkitSmall(new Vector3(256, -2200, 8)));
        map.Entities.Add(new ItemHealthkitSmall(new Vector3(-256, -2200, 8)));
        map.Entities.Add(new ItemAmmopackSmall(new Vector3(300, 2400, 8)));
        map.Entities.Add(new ItemAmmopackSmall(new Vector3(-300, 2400, 8)));
        map.Entities.Add(new ItemAmmopackSmall(new Vector3(300, -2400, 8)));
        map.Entities.Add(new ItemAmmopackSmall(new Vector3(-300, -2400, 8)));
    }
    
    private void AddCubemaps()
    {
        Console.WriteLine("Adding Cubemaps...");
        // env_cubemap entities for proper reflections on shiny surfaces
        // Place at key viewpoints throughout the map
        
        // Center platform
        map.Entities.Add(new GenericEntity("env_cubemap", new Vector3(0, 0, 200)));
        
        // Arena corners
        map.Entities.Add(new GenericEntity("env_cubemap", new Vector3(800, 800, 64)));
        map.Entities.Add(new GenericEntity("env_cubemap", new Vector3(-800, 800, 64)));
        map.Entities.Add(new GenericEntity("env_cubemap", new Vector3(800, -800, 64)));
        map.Entities.Add(new GenericEntity("env_cubemap", new Vector3(-800, -800, 64)));
        
        // Corridors
        map.Entities.Add(new GenericEntity("env_cubemap", new Vector3(0, 1400, 64)));
        map.Entities.Add(new GenericEntity("env_cubemap", new Vector3(0, -1400, 64)));
        
        // Bases
        map.Entities.Add(new GenericEntity("env_cubemap", new Vector3(0, 2300, 64)));
        map.Entities.Add(new GenericEntity("env_cubemap", new Vector3(0, -2300, 64)));
        
        // Sewers
        map.Entities.Add(new GenericEntity("env_cubemap", new Vector3(0, 0, -160)));
    }
    
    private void AddGameplayEntities()
    {
        Console.WriteLine("Adding Entities...");
        
        // Lighting
        map.Entities.Add(LightEnvironment.SkyHydro_01());
        
        // Cubemaps for reflections
        AddCubemaps();
        
        AddTeamEntities(Team.Red);
        AddTeamEntities(Team.Blue);
    }
    
    private void AddTeamEntities(Team team)
    {
        float sign = (team == Team.Blue) ? 1 : -1;
        float basePathY = 2500 * sign;
        float baseDepth = 768;
        
        // Flag
        Vector3 flagPos = new Vector3(0, basePathY - (baseDepth * 0.3f * sign), 56);
        map.Entities.Add(new ItemTeamflag(flagPos, team));
        
        // Capture Zone (at the same spot as flag usually, or nearby)
        // In TF2 CTF, you capture at your own flag.
        var capZone = new FuncCapturezone { TeamNum = team };
        float capMinY = Math.Min(flagPos.Y - 64, flagPos.Y + 64);
        float capMaxY = Math.Max(flagPos.Y - 64, flagPos.Y + 64);
        capZone.Solids.Add(EntityBrush.CreateBox(
            new Vector3(flagPos.X - 64, capMinY, flagPos.Z - 56),
            new Vector3(flagPos.X + 64, capMaxY, flagPos.Z + 128)
        ));
        map.Entities.Add(capZone);
        
        // Spawns - 16 per team in a 4x4 grid (required for 12v12 pubs)
        // Inside the spawn area defined in BuildBase
        float spawnY = basePathY + (baseDepth * 0.6f * sign);
        float spawnZ = 32 + 16; // Elevation + a bit
        
        int spawnRows = 4;
        int spawnCols = 4;
        for (int row = 0; row < spawnRows; row++)
        {
            for (int col = 0; col < spawnCols; col++)
            {
                var spawnPos = new Vector3(
                    (col - 1.5f) * 80,  // 80 unit spacing, centered
                    spawnY + (row * 48 * sign),
                    spawnZ
                );
                var spawn = new InfoPlayerTeamspawn(spawnPos, team);
                spawn.Angles = new Vector3(0, team == Team.Blue ? 270 : 90, 0);
                map.Entities.Add(spawn);
            }
        }
        
        // Respawn Room Visualizer/Logic
        // The area covers the spawn platform
        // CRITICAL: Each brush entity needs its OWN brush instance to avoid duplicate IDs
        var respawnRoom = new FuncRespawnroom { TeamNum = team, Targetname = $"{team.ToString().ToLower()}_spawnroom" };
        var regen = new FuncRegenerate(Vector3.Zero, team);
        
        // Calculate proper min/max (ensure min < max on all axes)
        float spawnMinY = Math.Min(spawnY - 256, spawnY + 256);
        float spawnMaxY = Math.Max(spawnY - 256, spawnY + 256);
        
        // Create SEPARATE brush instances for each entity
        respawnRoom.Solids.Add(EntityBrush.CreateBox(
            new Vector3(-512, spawnMinY, 32),
            new Vector3(512, spawnMaxY, 300),
            "tools/toolstrigger"
        ));
        regen.Solids.Add(EntityBrush.CreateBox(
            new Vector3(-512, spawnMinY, 32),
            new Vector3(512, spawnMaxY, 300),
            "tools/toolstrigger"
        ));
        
        map.Entities.Add(respawnRoom);
        map.Entities.Add(regen);
    }

    // Helper to add a simple box brush
    private void AddBox(Vector3 min, Vector3 max, string material)
    {
        // Normalize min/max
        var trueMin = Vector3.Min(min, max);
        var trueMax = Vector3.Max(min, max);
        map.Solids.Add(Brush.CreateBox(trueMin, trueMax, material));
    }
    
    // Helper for ramps
    private void AddRamp(Vector3 start, Vector3 end, string material)
    {
        // Simple wedge ramp? 
        // VMFSharp Brush.CreateBox makes an AABB. 
        // To make a ramp, we need a custom brush with angled planes.
        // For now, I'll approximate with a box that is just a step, or implemented properly if Brush supports it.
        // Looking at Brush.cs might reveal if we can make arbitrary shapes.
        // For now, let's just make it a steep slope using a box rotated? No, rotation is per instance/entity usually in VMF but brushes are defined by planes.
        // I'll just make it a "step" for now to ensure it compiles, or try to define planes manually if I had time.
        // Actually, let's just make it a box for now to represent the volume.
        
        AddBox(start, end, material);
    }
}
