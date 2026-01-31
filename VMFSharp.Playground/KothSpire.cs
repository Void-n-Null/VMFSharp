using System.Numerics;
using VMFSharp;
using VMFSharp.Entities;
using VMFSharp.GameModes;
using VMFSharp.Groups;
using VMFSharp.Materials;

namespace VMFSharp.Playground;

/// <summary>
/// KOTH map with a central spire structure.
/// The control point is inside the spire at ground level, with an upper
/// balcony/fighting area that provides height advantage but is outside the capture zone.
/// </summary>
public static class KothSpire
{
    // Map dimensions
    private const float SkySize = 3072;
    private const float SkyThick = 64;
    private const float SkyFloorZ = -128;
    private const float SkyCeilingZ = 1024;
    
    // Materials - using actual TF2 materials from Mat class
    private static readonly string SkyMat = Mat.TOOLS.Toolsskybox;
    private static readonly string FloorMat = Mat.CONCRETE.Concretefloor002;
    private static readonly string WallMat = Mat.BRICK.Brickwall003a;
    private static readonly string MetalMat = Mat.METAL.Floorplate01;
    private static readonly string TrimMat = Mat.METAL.Metaltrim01;
    private static readonly string SpireBaseMat = Mat.CONCRETE.Concretewall007;
    private static readonly string SpireUpperMat = Mat.METAL.Metalwall001;
    private static readonly string TriggerMat = Mat.TOOLS.Toolstrigger;
    
    // Spire dimensions
    private const float SpireRadius = 256;
    private const float SpireInnerRadius = 192;
    private const float SpireGroundHeight = 192;      // Height of ground floor walls
    private const float SpireUpperFloorZ = 192;       // Z of upper floor
    private const float SpireUpperHeight = 384;       // Total height of spire
    private const float SpireEntryWidth = 96;         // Width of doorways
    
    // Spawn positions
    private const float SpawnDistanceX = 1800;
    private const float SpawnRoomWidth = 384;
    private const float SpawnRoomDepth = 256;
    private const float SpawnRoomHeight = 192;
    
    public static void Main(string[] args)
    {
        var map = new KOTHMap { Skyname = "sky_hydro_01" };
        
        // ===========================================
        // SKYBOX
        // ===========================================
        CreateSkybox(map);
        
        // ===========================================
        // MAIN PLAY AREA
        // ===========================================
        CreatePlayArea(map);
        
        // ===========================================
        // CENTRAL SPIRE
        // ===========================================
        CreateSpire(map);
        
        // ===========================================
        // RED TEAM SPAWN
        // ===========================================
        CreateTeamSpawn(map, Team.Red, -SpawnDistanceX);
        
        // ===========================================
        // BLUE TEAM SPAWN
        // ===========================================
        CreateTeamSpawn(map, Team.Blue, SpawnDistanceX);
        
        // ===========================================
        // KOTH ENTITIES
        // ===========================================
        CreateKothEntities(map);
        
        // ===========================================
        // LIGHTING
        // ===========================================
        map.Entities.Add(LightEnvironment.SkyHydro_01());
        
        // ===========================================
        // PICKUPS
        // ===========================================
        CreatePickups(map);
        
        // ===========================================
        // OUTPUT
        // ===========================================
        var vmf = map.ToVmf();
        var outputPath = Path.Combine(AppContext.BaseDirectory, "koth_spire.vmf");
        File.WriteAllText(outputPath, vmf);
        
        Console.WriteLine($"Wrote map to: {outputPath}");
        Console.WriteLine($"Brushes: {map.Solids.Count}");
        Console.WriteLine($"Entities: {map.Entities.Count}");
    }
    
    private static void CreateSkybox(KOTHMap map)
    {
        // Skybox floor
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-SkySize, -SkySize, SkyFloorZ - SkyThick),
            new Vector3(SkySize, SkySize, SkyFloorZ),
            SkyMat));
        
        // Skybox ceiling
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-SkySize, -SkySize, SkyCeilingZ),
            new Vector3(SkySize, SkySize, SkyCeilingZ + SkyThick),
            SkyMat));
        
        // Skybox walls
        map.Solids.Add(Brush.CreateBox(new Vector3(-SkySize - SkyThick, -SkySize, SkyFloorZ), new Vector3(-SkySize, SkySize, SkyCeilingZ), SkyMat));
        map.Solids.Add(Brush.CreateBox(new Vector3(SkySize, -SkySize, SkyFloorZ), new Vector3(SkySize + SkyThick, SkySize, SkyCeilingZ), SkyMat));
        map.Solids.Add(Brush.CreateBox(new Vector3(-SkySize, -SkySize - SkyThick, SkyFloorZ), new Vector3(SkySize, -SkySize, SkyCeilingZ), SkyMat));
        map.Solids.Add(Brush.CreateBox(new Vector3(-SkySize, SkySize, SkyFloorZ), new Vector3(SkySize, SkySize + SkyThick, SkyCeilingZ), SkyMat));
    }
    
    private static void CreatePlayArea(KOTHMap map)
    {
        // Main floor - large flat area
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-2500, -1200, -64),
            new Vector3(2500, 1200, 0),
            FloorMat));
        
        // Perimeter walls (low walls for visual boundary)
        const float wallHeight = 256;
        
        // North wall
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-2500, 1168, 0),
            new Vector3(2500, 1200, wallHeight),
            WallMat));
        
        // South wall
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-2500, -1200, 0),
            new Vector3(2500, -1168, wallHeight),
            WallMat));
        
        // Cover blocks around the map for tactical gameplay
        // Near red side
        CreateCoverBlock(map, -1200, -300, 128, 192);
        CreateCoverBlock(map, -1200, 300, 128, 192);
        
        // Near blue side  
        CreateCoverBlock(map, 1200, -300, 128, 192);
        CreateCoverBlock(map, 1200, 300, 128, 192);
        
        // Mid-field cover (angled toward center)
        CreateCoverBlock(map, -600, -500, 96, 128);
        CreateCoverBlock(map, -600, 500, 96, 128);
        CreateCoverBlock(map, 600, -500, 96, 128);
        CreateCoverBlock(map, 600, 500, 96, 128);
        
        // Ramps leading up to elevated walkways on sides
        CreateSideWalkways(map);
    }
    
    private static void CreateCoverBlock(KOTHMap map, float x, float y, float size, float height)
    {
        map.Solids.Add(Brush.CreateBox(
            new Vector3(x - size/2, y - size/2, 0),
            new Vector3(x + size/2, y + size/2, height),
            WallMat));
    }
    
    private static void CreateSideWalkways(KOTHMap map)
    {
        const float walkwayHeight = 128;
        const float walkwayWidth = 192;
        const float walkwayLength = 800;
        
        // North elevated walkway (runs parallel to north wall)
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-walkwayLength/2, 800, 0),
            new Vector3(walkwayLength/2, 800 + walkwayWidth, walkwayHeight),
            MetalMat));
        
        // Ramps up to north walkway
        CreateRamp(map, -walkwayLength/2 - 128, 800, 0, walkwayHeight, 128, walkwayWidth, true);
        CreateRamp(map, walkwayLength/2, 800, 0, walkwayHeight, 128, walkwayWidth, false);
        
        // South elevated walkway
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-walkwayLength/2, -800 - walkwayWidth, 0),
            new Vector3(walkwayLength/2, -800, walkwayHeight),
            MetalMat));
        
        // Ramps up to south walkway
        CreateRamp(map, -walkwayLength/2 - 128, -800 - walkwayWidth, 0, walkwayHeight, 128, walkwayWidth, true);
        CreateRamp(map, walkwayLength/2, -800 - walkwayWidth, 0, walkwayHeight, 128, walkwayWidth, false);
    }
    
    private static void CreateRamp(KOTHMap map, float x, float y, float zBottom, float zTop, float length, float width, bool slopePositiveX)
    {
        // Create ramp as a wedge using world brush
        // For simplicity, create a stepped ramp
        const int steps = 4;
        float stepLength = length / steps;
        float stepHeight = (zTop - zBottom) / steps;
        
        for (int i = 0; i < steps; i++)
        {
            float stepX = slopePositiveX ? x + i * stepLength : x + (steps - 1 - i) * stepLength;
            float stepZ = zBottom + i * stepHeight;
            
            map.Solids.Add(Brush.CreateBox(
                new Vector3(stepX, y, 0),
                new Vector3(stepX + stepLength, y + width, stepZ + stepHeight),
                MetalMat));
        }
    }
    
    private static void CreateSpire(KOTHMap map)
    {
        // The spire is an octagonal structure with:
        // - Ground floor with 4 entrances (N, S, E, W)
        // - Inner area where the control point sits
        // - Upper floor/balcony with railings
        // - Ramps/stairs inside to reach upper level
        
        // We'll approximate the octagon with 8 wall segments
        // For VMF compatibility, we'll use rectangular brushes arranged to form the shape
        
        // Spire base - 8 wall segments forming octagon with 4 doorways
        CreateOctagonalWalls(map, 0, 0, SpireRadius, SpireInnerRadius, 0, SpireGroundHeight, SpireBaseMat, true);
        
        // Upper floor (ring-shaped platform inside the spire)
        CreateUpperFloor(map);
        
        // Upper walls (continue the octagon above)
        CreateOctagonalWalls(map, 0, 0, SpireRadius, SpireInnerRadius, SpireUpperFloorZ, SpireUpperHeight, SpireUpperMat, false);
        
        // Spire roof (octagonal)
        CreateSpireRoof(map);
        
        // Internal ramps to upper level
        CreateInternalRamps(map);
        
        // Railings on upper floor
        CreateUpperRailings(map);
    }
    
    private static void CreateOctagonalWalls(KOTHMap map, float centerX, float centerY, float outerR, float innerR, float zBottom, float zTop, string material, bool withDoorways)
    {
        // Create 8 wall segments arranged in octagon
        // Doorways on N (+Y), S (-Y), E (+X), W (-X) if requested
        
        float wallThick = outerR - innerR;
        float segmentWidth = outerR * 0.765f; // Approximate for octagon
        
        // Cardinal directions have doorways (if enabled)
        // Diagonal sections are solid
        
        // North wall (+Y) - has doorway
        if (withDoorways)
        {
            // Left portion
            map.Solids.Add(Brush.CreateBox(
                new Vector3(centerX - segmentWidth/2, centerY + innerR, zBottom),
                new Vector3(centerX - SpireEntryWidth/2, centerY + outerR, zTop),
                material));
            // Right portion
            map.Solids.Add(Brush.CreateBox(
                new Vector3(centerX + SpireEntryWidth/2, centerY + innerR, zBottom),
                new Vector3(centerX + segmentWidth/2, centerY + outerR, zTop),
                material));
        }
        else
        {
            map.Solids.Add(Brush.CreateBox(
                new Vector3(centerX - segmentWidth/2, centerY + innerR, zBottom),
                new Vector3(centerX + segmentWidth/2, centerY + outerR, zTop),
                material));
        }
        
        // South wall (-Y) - has doorway
        if (withDoorways)
        {
            map.Solids.Add(Brush.CreateBox(
                new Vector3(centerX - segmentWidth/2, centerY - outerR, zBottom),
                new Vector3(centerX - SpireEntryWidth/2, centerY - innerR, zTop),
                material));
            map.Solids.Add(Brush.CreateBox(
                new Vector3(centerX + SpireEntryWidth/2, centerY - outerR, zBottom),
                new Vector3(centerX + segmentWidth/2, centerY - innerR, zTop),
                material));
        }
        else
        {
            map.Solids.Add(Brush.CreateBox(
                new Vector3(centerX - segmentWidth/2, centerY - outerR, zBottom),
                new Vector3(centerX + segmentWidth/2, centerY - innerR, zTop),
                material));
        }
        
        // East wall (+X) - has doorway  
        if (withDoorways)
        {
            map.Solids.Add(Brush.CreateBox(
                new Vector3(centerX + innerR, centerY - segmentWidth/2, zBottom),
                new Vector3(centerX + outerR, centerY - SpireEntryWidth/2, zTop),
                material));
            map.Solids.Add(Brush.CreateBox(
                new Vector3(centerX + innerR, centerY + SpireEntryWidth/2, zBottom),
                new Vector3(centerX + outerR, centerY + segmentWidth/2, zTop),
                material));
        }
        else
        {
            map.Solids.Add(Brush.CreateBox(
                new Vector3(centerX + innerR, centerY - segmentWidth/2, zBottom),
                new Vector3(centerX + outerR, centerY + segmentWidth/2, zTop),
                material));
        }
        
        // West wall (-X) - has doorway
        if (withDoorways)
        {
            map.Solids.Add(Brush.CreateBox(
                new Vector3(centerX - outerR, centerY - segmentWidth/2, zBottom),
                new Vector3(centerX - innerR, centerY - SpireEntryWidth/2, zTop),
                material));
            map.Solids.Add(Brush.CreateBox(
                new Vector3(centerX - outerR, centerY + SpireEntryWidth/2, zBottom),
                new Vector3(centerX - innerR, centerY + segmentWidth/2, zTop),
                material));
        }
        else
        {
            map.Solids.Add(Brush.CreateBox(
                new Vector3(centerX - outerR, centerY - segmentWidth/2, zBottom),
                new Vector3(centerX - innerR, centerY + segmentWidth/2, zTop),
                material));
        }
        
        // Diagonal corner pieces (NE, NW, SE, SW)
        float diagOffset = outerR * 0.6f;
        float diagSize = outerR * 0.5f;
        
        // NE corner
        map.Solids.Add(Brush.CreateBox(
            new Vector3(centerX + diagOffset - diagSize/4, centerY + diagOffset - diagSize/4, zBottom),
            new Vector3(centerX + diagOffset + diagSize/4, centerY + diagOffset + diagSize/4, zTop),
            material));
        
        // NW corner
        map.Solids.Add(Brush.CreateBox(
            new Vector3(centerX - diagOffset - diagSize/4, centerY + diagOffset - diagSize/4, zBottom),
            new Vector3(centerX - diagOffset + diagSize/4, centerY + diagOffset + diagSize/4, zTop),
            material));
        
        // SE corner
        map.Solids.Add(Brush.CreateBox(
            new Vector3(centerX + diagOffset - diagSize/4, centerY - diagOffset - diagSize/4, zBottom),
            new Vector3(centerX + diagOffset + diagSize/4, centerY - diagOffset + diagSize/4, zTop),
            material));
        
        // SW corner
        map.Solids.Add(Brush.CreateBox(
            new Vector3(centerX - diagOffset - diagSize/4, centerY - diagOffset - diagSize/4, zBottom),
            new Vector3(centerX - diagOffset + diagSize/4, centerY - diagOffset + diagSize/4, zTop),
            material));
    }
    
    private static void CreateUpperFloor(KOTHMap map)
    {
        // Ring-shaped floor at SpireUpperFloorZ
        // Create as 4 segments with a hole in the middle for visibility to point below
        
        float innerHole = 64; // Small hole to see point below
        float floorThick = 16;
        
        // North section
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-SpireInnerRadius + 32, innerHole, SpireUpperFloorZ - floorThick),
            new Vector3(SpireInnerRadius - 32, SpireInnerRadius - 32, SpireUpperFloorZ),
            MetalMat));
        
        // South section
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-SpireInnerRadius + 32, -SpireInnerRadius + 32, SpireUpperFloorZ - floorThick),
            new Vector3(SpireInnerRadius - 32, -innerHole, SpireUpperFloorZ),
            MetalMat));
        
        // East section
        map.Solids.Add(Brush.CreateBox(
            new Vector3(innerHole, -innerHole, SpireUpperFloorZ - floorThick),
            new Vector3(SpireInnerRadius - 32, innerHole, SpireUpperFloorZ),
            MetalMat));
        
        // West section
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-SpireInnerRadius + 32, -innerHole, SpireUpperFloorZ - floorThick),
            new Vector3(-innerHole, innerHole, SpireUpperFloorZ),
            MetalMat));
    }
    
    private static void CreateSpireRoof(KOTHMap map)
    {
        // Simple flat roof
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-SpireRadius, -SpireRadius, SpireUpperHeight),
            new Vector3(SpireRadius, SpireRadius, SpireUpperHeight + 16),
            TrimMat));
    }
    
    private static void CreateInternalRamps(KOTHMap map)
    {
        // Two ramps on opposite sides (NE and SW) going up to the upper floor
        float rampWidth = 64;
        float rampLength = 128;
        
        // NE ramp (starts from ground, goes up along NE wall)
        int steps = 6;
        float stepHeight = SpireUpperFloorZ / steps;
        float stepLength = rampLength / steps;
        
        for (int i = 0; i < steps; i++)
        {
            float x = 80 + i * stepLength * 0.3f;
            float y = 80 + i * stepLength * 0.3f;
            float z = i * stepHeight;
            
            map.Solids.Add(Brush.CreateBox(
                new Vector3(x, y, z),
                new Vector3(x + rampWidth, y + rampWidth, z + stepHeight),
                MetalMat));
        }
        
        // SW ramp (mirror of NE)
        for (int i = 0; i < steps; i++)
        {
            float x = -80 - rampWidth - i * stepLength * 0.3f;
            float y = -80 - rampWidth - i * stepLength * 0.3f;
            float z = i * stepHeight;
            
            map.Solids.Add(Brush.CreateBox(
                new Vector3(x, y, z),
                new Vector3(x + rampWidth, y + rampWidth, z + stepHeight),
                MetalMat));
        }
    }
    
    private static void CreateUpperRailings(KOTHMap map)
    {
        // Low walls/railings around the upper floor opening
        float railHeight = 48;
        float railThick = 8;
        float innerEdge = 64;
        
        // North railing
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-innerEdge, innerEdge, SpireUpperFloorZ),
            new Vector3(innerEdge, innerEdge + railThick, SpireUpperFloorZ + railHeight),
            TrimMat));
        
        // South railing
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-innerEdge, -innerEdge - railThick, SpireUpperFloorZ),
            new Vector3(innerEdge, -innerEdge, SpireUpperFloorZ + railHeight),
            TrimMat));
        
        // East railing
        map.Solids.Add(Brush.CreateBox(
            new Vector3(innerEdge, -innerEdge, SpireUpperFloorZ),
            new Vector3(innerEdge + railThick, innerEdge, SpireUpperFloorZ + railHeight),
            TrimMat));
        
        // West railing
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-innerEdge - railThick, -innerEdge, SpireUpperFloorZ),
            new Vector3(-innerEdge, innerEdge, SpireUpperFloorZ + railHeight),
            TrimMat));
    }
    
    private static void CreateTeamSpawn(KOTHMap map, Team team, float xOffset)
    {
        float yCenter = 0;
        float spawnZ = 16; // Above floor
        bool facingPositiveX = xOffset < 0; // Red faces +X, Blue faces -X
        float yaw = facingPositiveX ? 0 : 180;
        
        // Spawn room structure
        float roomMinX = xOffset - (facingPositiveX ? 0 : SpawnRoomDepth);
        float roomMaxX = xOffset + (facingPositiveX ? SpawnRoomDepth : 0);
        
        // Floor of spawn room (slightly raised)
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX, yCenter - SpawnRoomWidth/2, -64),
            new Vector3(roomMaxX, yCenter + SpawnRoomWidth/2, 0),
            FloorMat));
        
        // Back wall
        float backWallX = facingPositiveX ? roomMinX : roomMaxX;
        map.Solids.Add(Brush.CreateBox(
            new Vector3(backWallX - 16, yCenter - SpawnRoomWidth/2, 0),
            new Vector3(backWallX + 16, yCenter + SpawnRoomWidth/2, SpawnRoomHeight),
            WallMat));
        
        // Side walls
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX, yCenter - SpawnRoomWidth/2 - 16, 0),
            new Vector3(roomMaxX, yCenter - SpawnRoomWidth/2, SpawnRoomHeight),
            WallMat));
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX, yCenter + SpawnRoomWidth/2, 0),
            new Vector3(roomMaxX, yCenter + SpawnRoomWidth/2 + 16, SpawnRoomHeight),
            WallMat));
        
        // Ceiling
        map.Solids.Add(Brush.CreateBox(
            new Vector3(roomMinX, yCenter - SpawnRoomWidth/2, SpawnRoomHeight),
            new Vector3(roomMaxX, yCenter + SpawnRoomWidth/2, SpawnRoomHeight + 16),
            WallMat));
        
        // Spawn points (3x3 grid)
        // Players are ~50x50 units, so need at least 32 units from walls and 64 between spawns
        // See PlayerDimensions class for reference values
        const float spawnSpacing = 64f; // PlayerDimensions.SpawnSpacing
        
        for (int row = -1; row <= 1; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                // Start spawns 48 units from back wall (32 clearance + 16 margin), space 64 apart
                float distFromBack = 48 + col * spawnSpacing;
                float spawnX = xOffset + (facingPositiveX ? 1 : -1) * distFromBack;
                float spawnY = yCenter + row * 96;
                
                var spawn = new InfoPlayerTeamspawn(new Vector3(spawnX, spawnY, spawnZ), team)
                {
                    Angles = new Vector3(0, yaw, 0)
                };
                map.Entities.Add(spawn);
            }
        }
        
        // Func_respawnroom (covers entire spawn room)
        var respawnRoom = new FuncRespawnroom
        {
            TeamNum = team,
            Targetname = $"{(team == Team.Red ? "red" : "blue")}_respawnroom"
        };
        respawnRoom.Solids.Add(EntityBrush.CreateBox(
            new Vector3(roomMinX + 16, yCenter - SpawnRoomWidth/2 + 16, 0),
            new Vector3(roomMaxX - 16, yCenter + SpawnRoomWidth/2 - 16, SpawnRoomHeight - 16),
            TriggerMat));
        map.Entities.Add(respawnRoom);
        
        // Resupply locker using EntityGroup (includes prop + func_regenerate)
        // Place against the back wall, facing into the room
        float lockerX = xOffset + (facingPositiveX ? 32 : -32);
        float lockerYaw = facingPositiveX ? 0 : 180; // Face into room
        
        var locker = new ResupplyLocker(team)
        {
            FacingYaw = lockerYaw,
            TriggerWidth = 128,
            TriggerDepth = 96,
            TriggerHeight = 128
        };
        locker.WithPrefix($"{(team == Team.Red ? "red" : "blu")}_spawn_")
              .At(new Vector3(lockerX, yCenter, 0));
        locker.AddToMap(map);
    }
    
    private static void CreateKothEntities(KOTHMap map)
    {
        // Use KothControlPoint group for complete KOTH setup
        // This includes: control point, capture area, tf_logic_koth, tf_gamerules, logic_auto, and visual prop
        var kothPoint = new KothControlPoint
        {
            PointName = "The Spire",
            CaptureTime = 5f,
            TimerLength = 180,           // 3 minutes to win
            UnlockPointDelay = 10,       // 10 seconds before point unlocks
            CaptureAreaSize = (SpireInnerRadius - 32) * 2,  // Fit inside spire
            CaptureAreaHeight = SpireUpperFloorZ - 16,      // Up to upper floor
            IncludeCapPointProp = true,  // Visual cap point base
            IncludeKothLogic = true,
            IncludeGamerules = true,
            IncludeLogicAuto = true
        };
        kothPoint.WithPrefix("spire_").At(new Vector3(0, 0, 0));
        kothPoint.AddToMap(map);
    }
    
    private static void CreatePickups(KOTHMap map)
    {
        // Health and ammo pickups around the map
        
        // Medium health near each spawn approach
        map.Entities.Add(new ItemHealthkitMedium(new Vector3(-1000, 0, 8)));
        map.Entities.Add(new ItemHealthkitMedium(new Vector3(1000, 0, 8)));
        
        // Small health near spire entrances
        map.Entities.Add(new ItemHealthkitSmall(new Vector3(0, 350, 8)));
        map.Entities.Add(new ItemHealthkitSmall(new Vector3(0, -350, 8)));
        map.Entities.Add(new ItemHealthkitSmall(new Vector3(350, 0, 8)));
        map.Entities.Add(new ItemHealthkitSmall(new Vector3(-350, 0, 8)));
        
        // Medium ammo near cover blocks
        map.Entities.Add(new ItemAmmopackMedium(new Vector3(-1200, 0, 8)));
        map.Entities.Add(new ItemAmmopackMedium(new Vector3(1200, 0, 8)));
        
        // Small ammo on elevated walkways
        map.Entities.Add(new ItemAmmopackSmall(new Vector3(0, 900, 136)));
        map.Entities.Add(new ItemAmmopackSmall(new Vector3(0, -900, 136)));
        
        // Full health inside spire on upper level (reward for taking height)
        map.Entities.Add(new ItemHealthkitFull(new Vector3(0, 0, SpireUpperFloorZ + 8)));
    }
}


