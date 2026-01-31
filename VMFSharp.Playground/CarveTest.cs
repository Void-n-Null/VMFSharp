using System.Numerics;
using VMFSharp;
using VMFSharp.Materials;

namespace VMFSharp.Playground;

/// <summary>
/// Demonstrates the BrushCarve tool for creating windows and other openings.
/// Creates a building with multiple walls, then carves window holes through them
/// and fills with glass.
/// </summary>
public static class CarveTest
{
    // Building dimensions
    private const float BuildingWidth = 512f;   // X
    private const float BuildingDepth = 512f;   // Y
    private const float BuildingHeight = 256f;  // Z
    private const float WallThickness = 16f;
    private const float FloorZ = 0f;
    
    // Materials
    private static readonly string WallMat = Mat.BRICK.Brickwall003a;
    private static readonly string FloorMat = Mat.CONCRETE.Concretefloor002;
    private static readonly string GlassMat = Mat.GLASS.Glasswindow001a;
    private static readonly string SkyMat = Mat.TOOLS.Toolsskybox;
    
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Carve Tool Test ===\n");
        
        var map = new Map { Skyname = "sky_hydro_01" };
        
        // Create a simple skybox
        CreateSkybox(map);
        
        // Create a building with solid walls
        Console.WriteLine("Creating building with solid walls...");
        CreateBuilding(map);
        
        int initialSolidCount = map.Solids.Count;
        Console.WriteLine($"  Initial solid count: {initialSolidCount}");
        
        // Now carve windows through the walls!
        Console.WriteLine("\nCarving windows...");
        
        // Window 1: Front wall, centered window
        var window1Result = map.Carve(
            new Vector3(-64, BuildingDepth / 2 - WallThickness - 1, FloorZ + 64),
            new Vector3(64, BuildingDepth / 2 + WallThickness + 1, FloorZ + 192),
            GlassMat
        );
        Console.WriteLine($"  Window 1 (front): Carved {window1Result.SolidsCarved} solid(s), created {window1Result.SolidsCreated} pieces, {window1Result.FillCount} glass fill(s)");
        
        // Window 2: Left wall window
        var window2Result = map.Carve(
            new Vector3(-BuildingWidth / 2 - WallThickness - 1, -64, FloorZ + 48),
            new Vector3(-BuildingWidth / 2 + WallThickness + 1, 64, FloorZ + 160),
            GlassMat
        );
        Console.WriteLine($"  Window 2 (left): Carved {window2Result.SolidsCarved} solid(s), created {window2Result.SolidsCreated} pieces, {window2Result.FillCount} glass fill(s)");
        
        // Window 3: Right wall with TWO windows side by side
        // First window
        var window3aResult = map.Carve(
            new Vector3(BuildingWidth / 2 - WallThickness - 1, -150, FloorZ + 48),
            new Vector3(BuildingWidth / 2 + WallThickness + 1, -50, FloorZ + 160),
            GlassMat
        );
        Console.WriteLine($"  Window 3a (right): Carved {window3aResult.SolidsCarved} solid(s), created {window3aResult.SolidsCreated} pieces, {window3aResult.FillCount} glass fill(s)");
        
        // Second window
        var window3bResult = map.Carve(
            new Vector3(BuildingWidth / 2 - WallThickness - 1, 50, FloorZ + 48),
            new Vector3(BuildingWidth / 2 + WallThickness + 1, 150, FloorZ + 160),
            GlassMat
        );
        Console.WriteLine($"  Window 3b (right): Carved {window3bResult.SolidsCarved} solid(s), created {window3bResult.SolidsCreated} pieces, {window3bResult.FillCount} glass fill(s)");
        
        // Doorway: Back wall - no glass fill (null material)
        var doorwayResult = map.Carve(
            new Vector3(-48, -BuildingDepth / 2 - WallThickness - 1, FloorZ),
            new Vector3(48, -BuildingDepth / 2 + WallThickness + 1, FloorZ + 128),
            null  // No fill for doorway!
        );
        Console.WriteLine($"  Doorway (back): Carved {doorwayResult.SolidsCarved} solid(s), created {doorwayResult.SolidsCreated} pieces, {doorwayResult.FillCount} fill(s)");
        
        // DEMO: Carve through multiple brushes at once
        // Create a partition wall through the middle, then carve a window that hits BOTH outer wall AND partition
        Console.WriteLine("\nCreating partition wall and carving through both walls...");
        
        // Partition wall (runs N-S through the middle)
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-8, -BuildingDepth / 2 + WallThickness, FloorZ),
            new Vector3(8, BuildingDepth / 2 - WallThickness, BuildingHeight),
            WallMat));
        
        int beforeMultiCarve = map.Solids.Count;
        
        // Carve a window that passes through BOTH the partition AND the left outer wall
        var multiCarveResult = map.Carve(
            new Vector3(-BuildingWidth / 2 - WallThickness - 1, 150, FloorZ + 80),
            new Vector3(WallThickness + 1, 230, FloorZ + 180),
            GlassMat
        );
        Console.WriteLine($"  Multi-wall window: Carved {multiCarveResult.SolidsCarved} solid(s), created {multiCarveResult.SolidsCreated} pieces, {multiCarveResult.FillCount} glass fills!");
        Console.WriteLine($"  (Each wall gets its own glass pane - no giant block between them!)");
        
        // Summary
        int finalSolidCount = map.Solids.Count;
        Console.WriteLine($"\n=== Results ===");
        Console.WriteLine($"  Starting solids: {initialSolidCount}");
        Console.WriteLine($"  After partition: {beforeMultiCarve}");
        Console.WriteLine($"  Final solids: {finalSolidCount}");
        Console.WriteLine($"  Total windows/doors carved: 6");
        
        // Add some lighting so you can see the glass
        AddLighting(map);
        
        // Write the VMF
        var vmf = map.ToVmf();
        var outputPath = Path.Combine(AppContext.BaseDirectory, "carve_test.vmf");
        File.WriteAllText(outputPath, vmf);
        
        Console.WriteLine($"\nWrote map to: {outputPath}");
        Console.WriteLine($"Final brush count: {map.Solids.Count}");
        Console.WriteLine($"Entity count: {map.Entities.Count}");
        Console.WriteLine("\nOpen in Hammer to see the carved windows with glass!");
    }
    
    private static void CreateSkybox(Map map)
    {
        float size = 1024;
        float thick = 64;
        float floor = -128;
        float ceiling = 512;
        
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
    }
    
    private static void CreateBuilding(Map map)
    {
        float halfW = BuildingWidth / 2;
        float halfD = BuildingDepth / 2;
        
        // Floor
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-halfW, -halfD, FloorZ - WallThickness),
            new Vector3(halfW, halfD, FloorZ),
            FloorMat));
        
        // Ceiling
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-halfW, -halfD, BuildingHeight),
            new Vector3(halfW, halfD, BuildingHeight + WallThickness),
            FloorMat));
        
        // Front wall (+Y)
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-halfW, halfD - WallThickness, FloorZ),
            new Vector3(halfW, halfD, BuildingHeight),
            WallMat));
        
        // Back wall (-Y)
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-halfW, -halfD, FloorZ),
            new Vector3(halfW, -halfD + WallThickness, BuildingHeight),
            WallMat));
        
        // Left wall (-X)
        map.Solids.Add(Brush.CreateBox(
            new Vector3(-halfW, -halfD + WallThickness, FloorZ),
            new Vector3(-halfW + WallThickness, halfD - WallThickness, BuildingHeight),
            WallMat));
        
        // Right wall (+X)
        map.Solids.Add(Brush.CreateBox(
            new Vector3(halfW - WallThickness, -halfD + WallThickness, FloorZ),
            new Vector3(halfW, halfD - WallThickness, BuildingHeight),
            WallMat));
    }
    
    private static void AddLighting(Map map)
    {
        // Add light_environment for outdoor lighting
        var lightEnv = VMFSharp.Entities.LightEnvironment.SkyHydro_01();
        map.Entities.Add(lightEnv);
        
        // Interior light
        var interiorLight = new VMFSharp.Entities.Light
        {
            Origin = new Vector3(0, 0, BuildingHeight - 32),
            LightColor = new SourceColor(255, 255, 220, 200)
        };
        map.Entities.Add(interiorLight);
    }
}
