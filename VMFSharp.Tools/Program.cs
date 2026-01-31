using System.Text;
using VMFSharp.Tools;

// Get the directory containing this project
var baseDir = Path.GetDirectoryName(AppContext.BaseDirectory)!;
// Navigate up to the repository root (look for the Data folder)
while (!Directory.Exists(Path.Combine(baseDir, "Data")) && baseDir.Length > 3)
    baseDir = Path.GetDirectoryName(baseDir)!;

// If we couldn't find the Data folder, try relative path from current directory
if (!Directory.Exists(Path.Combine(baseDir, "Data")))
{
    // Try going up from current directory
    baseDir = Environment.CurrentDirectory;
    while (!Directory.Exists(Path.Combine(baseDir, "Data")) && baseDir.Length > 3)
        baseDir = Path.GetDirectoryName(baseDir)!;
}

Console.WriteLine($"Using base directory: {baseDir}");
Console.WriteLine();
Console.WriteLine("NOTE: All entities are generated to /Generated/ at root level.");
Console.WriteLine("      Copy the ones you need to VMFSharp/Entities/");
Console.WriteLine();

// ============================================
// TF2 ENTITY GENERATION (from tf.fgd)
// ============================================
var fgdPath = Path.Combine(baseDir, "Data/tf.fgd");

if (File.Exists(fgdPath))
{
    Console.WriteLine($"Parsing FGD file: {fgdPath}");
    
    var parser = new FgdParser();
    var fgdContent = File.ReadAllText(fgdPath);
    var fgd = parser.Parse(fgdContent);
    
    Console.WriteLine($"Found {fgd.EntityClasses.Count} entity classes");
    Console.WriteLine($"Found {fgd.BaseClasses.Count} base classes");

    var generator = new EntityGenerator(fgd);
    var entityOutputDir = Path.Combine(baseDir, "Generated/TF2Entities");
    Directory.CreateDirectory(entityOutputDir);

    // Clean old generated files
    foreach (var file in Directory.GetFiles(entityOutputDir, "*.cs"))
        File.Delete(file);

    // Generate enums
    var enumsPath = Path.Combine(entityOutputDir, "TF2Enums.cs");
    File.WriteAllText(enumsPath, generator.GenerateEnumsFile());
    Console.WriteLine($"Generated: TF2Enums.cs");

    // Generate entity classes
    var entityCount = 0;
    foreach (var entity in fgd.EntityClasses.Values)
    {
        try
        {
            var content = generator.GenerateEntityFile(entity);
            var className = ToPascalCase(entity.ClassName);
            var filePath = Path.Combine(entityOutputDir, $"{className}.cs");
            File.WriteAllText(filePath, content);
            entityCount++;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Failed to generate {entity.ClassName}: {ex.Message}");
        }
    }

    Console.WriteLine($"Generated {entityCount} entity classes to {entityOutputDir}");
}
else
{
    Console.WriteLine($"Warning: FGD file not found at {fgdPath}, skipping entity generation");
}

Console.WriteLine("TF2 entity generation complete!");

// ============================================
// BASE SOURCE ENGINE ENTITY GENERATION (from base.fgd)
// ============================================
var baseFgdPath = Path.Combine(baseDir, "Data/base.fgd");

if (File.Exists(baseFgdPath))
{
    Console.WriteLine($"\nParsing base FGD file: {baseFgdPath}");
    
    var baseParser = new FgdParser();
    var baseFgdContent = File.ReadAllText(baseFgdPath);
    var baseFgd = baseParser.Parse(baseFgdContent);
    
    Console.WriteLine($"Found {baseFgd.EntityClasses.Count} base entity classes");
    Console.WriteLine($"Found {baseFgd.BaseClasses.Count} base classes");

    var baseGenerator = new EntityGenerator(baseFgd);
    var baseEntityOutputDir = Path.Combine(baseDir, "Generated/BaseEntities");
    Directory.CreateDirectory(baseEntityOutputDir);

    // Clean old generated files
    foreach (var file in Directory.GetFiles(baseEntityOutputDir, "*.cs"))
        File.Delete(file);

    // Generate enums for base entities
    var baseEnumsPath = Path.Combine(baseEntityOutputDir, "BaseEnums.cs");
    File.WriteAllText(baseEnumsPath, baseGenerator.GenerateEnumsFile());
    Console.WriteLine($"Generated: BaseEnums.cs");

    // Generate entity classes
    var baseEntityCount = 0;
    foreach (var entity in baseFgd.EntityClasses.Values)
    {
        try
        {
            var content = baseGenerator.GenerateEntityFile(entity);
            var className = ToPascalCase(entity.ClassName);
            var filePath = Path.Combine(baseEntityOutputDir, $"{className}.cs");
            File.WriteAllText(filePath, content);
            baseEntityCount++;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Failed to generate {entity.ClassName}: {ex.Message}");
        }
    }

    Console.WriteLine($"Generated {baseEntityCount} base entity classes to {baseEntityOutputDir}");
    Console.WriteLine("\nNOTE: Review generated files in /Generated/BaseEntities and copy desired entities to VMFSharp/Entities/");
}
else
{
    Console.WriteLine($"\nInfo: base.fgd not found at {baseFgdPath}, skipping base entity generation");
    Console.WriteLine("  To generate base Source entities, copy base.fgd from your TF2/Source SDK installation to Data/");
}

// ============================================
// HALFLIFE2 ENTITY GENERATION (from halflife2.fgd)
// ============================================
var hl2FgdPath = Path.Combine(baseDir, "Data/halflife2.fgd");

if (File.Exists(hl2FgdPath))
{
    Console.WriteLine($"\nParsing HL2 FGD file: {hl2FgdPath}");
    
    var hl2Parser = new FgdParser();
    var hl2FgdContent = File.ReadAllText(hl2FgdPath);
    var hl2Fgd = hl2Parser.Parse(hl2FgdContent);
    
    Console.WriteLine($"Found {hl2Fgd.EntityClasses.Count} HL2 entity classes");

    var hl2Generator = new EntityGenerator(hl2Fgd);
    var hl2EntityOutputDir = Path.Combine(baseDir, "Generated/HL2Entities");
    Directory.CreateDirectory(hl2EntityOutputDir);

    // Clean old generated files
    foreach (var file in Directory.GetFiles(hl2EntityOutputDir, "*.cs"))
        File.Delete(file);

    // Generate enums for HL2 entities
    var hl2EnumsPath = Path.Combine(hl2EntityOutputDir, "HL2Enums.cs");
    File.WriteAllText(hl2EnumsPath, hl2Generator.GenerateEnumsFile());
    Console.WriteLine($"Generated: HL2Enums.cs");

    // Generate entity classes
    var hl2EntityCount = 0;
    foreach (var entity in hl2Fgd.EntityClasses.Values)
    {
        try
        {
            var content = hl2Generator.GenerateEntityFile(entity);
            var className = ToPascalCase(entity.ClassName);
            var filePath = Path.Combine(hl2EntityOutputDir, $"{className}.cs");
            File.WriteAllText(filePath, content);
            hl2EntityCount++;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Failed to generate {entity.ClassName}: {ex.Message}");
        }
    }

    Console.WriteLine($"Generated {hl2EntityCount} HL2 entity classes to {hl2EntityOutputDir}");
}

Console.WriteLine("\n========================================");
Console.WriteLine("Code generation complete!");
Console.WriteLine("========================================");

// ============================================
// HELPER FUNCTIONS
// ============================================

static string SanitizeName(string name)
{
    var result = new StringBuilder();
    bool capitalizeNext = true;
    
    foreach (var c in name)
    {
        if (char.IsLetterOrDigit(c))
        {
            result.Append(capitalizeNext ? char.ToUpper(c) : c);
            capitalizeNext = false;
        }
        else
        {
            capitalizeNext = true;
        }
    }
    
    if (result.Length > 0 && char.IsDigit(result[0]))
        result.Insert(0, '_');
    
    return result.ToString();
}

static string ToPascalCase(string name)
{
    if (string.IsNullOrEmpty(name))
        return name;

    var result = new StringBuilder();
    bool capitalizeNext = true;

    foreach (var c in name)
    {
        if (char.IsLetterOrDigit(c))
        {
            result.Append(capitalizeNext ? char.ToUpper(c) : c);
            capitalizeNext = false;
        }
        else
        {
            capitalizeNext = true;
        }
    }

    var pascalName = result.ToString();
    if (pascalName.Length > 0 && char.IsDigit(pascalName[0]))
        pascalName = "_" + pascalName;

    return pascalName;
}

static string GenerateBrushEntityFile()
{
    var sb = new StringBuilder();
    sb.AppendLine("// Auto-generated from FGD file");
    sb.AppendLine("using System.Numerics;");
    sb.AppendLine("using System.Text;");
    sb.AppendLine();
    sb.AppendLine("namespace VMFSharp.Entities;");
    sb.AppendLine();
    sb.AppendLine("/// <summary>");
    sb.AppendLine("/// Base class for brush-based (solid) entities");
    sb.AppendLine("/// </summary>");
    sb.AppendLine("public abstract class BrushEntity : Entity");
    sb.AppendLine("{");
    sb.AppendLine("    /// <summary>");
    sb.AppendLine("    /// The solids that make up this brush entity.");
    sb.AppendLine("    /// For solid entities, brushes are defined in the 'solid' sub-block.");
    sb.AppendLine("    /// </summary>");
    sb.AppendLine("    public List<BrushSolid> Solids { get; } = new();");
    sb.AppendLine();
    sb.AppendLine("    protected BrushEntity() { }");
    sb.AppendLine();
    sb.AppendLine("    protected BrushEntity(Vector3 origin) : base(origin) { }");
    sb.AppendLine();
    sb.AppendLine("    /// <inheritdoc/>");
    sb.AppendLine("    public override string ToVmf(string indent = \"\")");
    sb.AppendLine("    {");
    sb.AppendLine("        var sb = new StringBuilder();");
    sb.AppendLine("        sb.AppendLine($\"{indent}entity\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}{{\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"id\\\" \\\"{Id}\\\"\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"classname\\\" \\\"{ClassName}\\\"\");");
    sb.AppendLine("        ");
    sb.AppendLine("        // Write targetname if set");
    sb.AppendLine("        if (!string.IsNullOrEmpty(Targetname))");
    sb.AppendLine("            sb.AppendLine($\"{indent}\\t\\\"targetname\\\" \\\"{Targetname}\\\"\");");
    sb.AppendLine("        ");
    sb.AppendLine("        // Write entity-specific properties");
    sb.AppendLine("        WriteProperties(sb, indent + \"\\t\");");
    sb.AppendLine("        ");
    sb.AppendLine("        // Write custom properties");
    sb.AppendLine("        foreach (var kvp in CustomProperties)");
    sb.AppendLine("            sb.AppendLine($\"{indent}\\t\\\"{kvp.Key}\\\" \\\"{kvp.Value}\\\"\");");
    sb.AppendLine("        ");
    sb.AppendLine("        // Write solids");
    sb.AppendLine("        foreach (var solid in Solids)");
    sb.AppendLine("            sb.Append(solid.ToVmf(indent + \"\\t\"));");
    sb.AppendLine("        ");
    sb.AppendLine("        // Write connections if any");
    sb.AppendLine("        if (Connections.Count > 0)");
    sb.AppendLine("        {");
    sb.AppendLine("            sb.AppendLine($\"{indent}\\tconnections\");");
    sb.AppendLine("            sb.AppendLine($\"{indent}\\t{{\");");
    sb.AppendLine("            foreach (var conn in Connections)");
    sb.AppendLine("                sb.AppendLine($\"{indent}\\t\\t\\\"{conn.OutputName}\\\" \\\"{conn.TargetEntity},{conn.InputName},{conn.Parameter},{conn.Delay},{conn.FireOnce}\\\"\");");
    sb.AppendLine("            sb.AppendLine($\"{indent}\\t}}\");");
    sb.AppendLine("        }");
    sb.AppendLine("        ");
    sb.AppendLine("        sb.AppendLine($\"{indent}}}\");");
    sb.AppendLine("        return sb.ToString();");
    sb.AppendLine("    }");
    sb.AppendLine("}");
    sb.AppendLine();
    sb.AppendLine("/// <summary>");
    sb.AppendLine("/// Represents a brush solid within a brush entity");
    sb.AppendLine("/// </summary>");
    sb.AppendLine("public class BrushSolid");
    sb.AppendLine("{");
    sb.AppendLine("    private static int _nextId = 1;");
    sb.AppendLine();
    sb.AppendLine("    public int Id { get; set; }");
    sb.AppendLine("    public List<BrushSide> Sides { get; } = new();");
    sb.AppendLine();
    sb.AppendLine("    public BrushSolid()");
    sb.AppendLine("    {");
    sb.AppendLine("        Id = _nextId++;");
    sb.AppendLine("    }");
    sb.AppendLine();
    sb.AppendLine("    public static void ResetIdCounter() => _nextId = 1;");
    sb.AppendLine();
    sb.AppendLine("    public string ToVmf(string indent = \"\")");
    sb.AppendLine("    {");
    sb.AppendLine("        var sb = new StringBuilder();");
    sb.AppendLine("        sb.AppendLine($\"{indent}solid\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}{{\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"id\\\" \\\"{Id}\\\"\");");
    sb.AppendLine("        foreach (var side in Sides)");
    sb.AppendLine("            sb.Append(side.ToVmf(indent + \"\\t\"));");
    sb.AppendLine("        sb.AppendLine($\"{indent}}}\");");
    sb.AppendLine("        return sb.ToString();");
    sb.AppendLine("    }");
    sb.AppendLine("}");
    sb.AppendLine();
    sb.AppendLine("/// <summary>");
    sb.AppendLine("/// Represents a side (face) of a brush");
    sb.AppendLine("/// </summary>");
    sb.AppendLine("public class BrushSide");
    sb.AppendLine("{");
    sb.AppendLine("    private static int _nextId = 1;");
    sb.AppendLine();
    sb.AppendLine("    public int Id { get; set; }");
    sb.AppendLine("    public Vector3 Plane1 { get; set; }");
    sb.AppendLine("    public Vector3 Plane2 { get; set; }");
    sb.AppendLine("    public Vector3 Plane3 { get; set; }");
    sb.AppendLine("    public string Material { get; set; } = \"DEV/DEV_MEASUREGENERIC01\";");
    sb.AppendLine("    public string UAxis { get; set; } = \"[1 0 0 0] 0.25\";");
    sb.AppendLine("    public string VAxis { get; set; } = \"[0 -1 0 0] 0.25\";");
    sb.AppendLine("    public float Rotation { get; set; }");
    sb.AppendLine("    public int LightmapScale { get; set; } = 16;");
    sb.AppendLine("    public int SmoothingGroups { get; set; }");
    sb.AppendLine();
    sb.AppendLine("    public BrushSide()");
    sb.AppendLine("    {");
    sb.AppendLine("        Id = _nextId++;");
    sb.AppendLine("    }");
    sb.AppendLine();
    sb.AppendLine("    public static void ResetIdCounter() => _nextId = 1;");
    sb.AppendLine();
    sb.AppendLine("    public string ToVmf(string indent = \"\")");
    sb.AppendLine("    {");
    sb.AppendLine("        var sb = new StringBuilder();");
    sb.AppendLine("        sb.AppendLine($\"{indent}side\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}{{\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"id\\\" \\\"{Id}\\\"\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"plane\\\" \\\"({Plane1.X} {Plane1.Y} {Plane1.Z}) ({Plane2.X} {Plane2.Y} {Plane2.Z}) ({Plane3.X} {Plane3.Y} {Plane3.Z})\\\"\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"material\\\" \\\"{Material}\\\"\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"uaxis\\\" \\\"{UAxis}\\\"\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"vaxis\\\" \\\"{VAxis}\\\"\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"rotation\\\" \\\"{Rotation}\\\"\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"lightmapscale\\\" \\\"{LightmapScale}\\\"\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"smoothing_groups\\\" \\\"{SmoothingGroups}\\\"\");");
    sb.AppendLine("        sb.AppendLine($\"{indent}}}\");");
    sb.AppendLine("        return sb.ToString();");
    sb.AppendLine("    }");
    sb.AppendLine("}");
    
    return sb.ToString();
}
