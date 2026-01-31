using System.Text;
using SteamDatabase.ValvePak;

var steamPath = "../VMFSharp/Data/tf2_misc_dir.vpk";

using var package = new Package();
package.Read(steamPath);

var materials = package.Entries
    .Where(kvp => kvp.Key == "vmt")
    .SelectMany(kvp => kvp.Value)
    .Select(e => e.DirectoryName + "/" + e.FileName)
    .Where(p => !string.IsNullOrEmpty(p))
    .Select(p => p.StartsWith("materials/", StringComparison.OrdinalIgnoreCase) 
        ? p.Substring("materials/".Length) 
        : p)
    .OrderBy(p => p)
    .ToList();
    
Console.WriteLine($"Found {materials.Count} materials");

var outputDir = "../VMFSharp/Generated/Materials";
Directory.CreateDirectory(outputDir);

// Clean old generated files
foreach (var file in Directory.GetFiles(outputDir, "*.cs"))
    File.Delete(file);

var grouped = materials.GroupBy(m => m.Split('/')[0].ToUpperInvariant());

foreach (var group in grouped)
{
    var className = SanitizeName(group.Key);
    var sb = new StringBuilder();
    
    sb.AppendLine("// Auto-generated from tf2_misc_dir.vpk");
    sb.AppendLine("namespace VMFSharp.Materials;");
    sb.AppendLine();
    sb.AppendLine("public static partial class Mat");
    sb.AppendLine("{");
    sb.AppendLine($"    public static class {className}");
    sb.AppendLine("    {");
    
    foreach (var mat in group)
    {
        var constName = SanitizeName(Path.GetFileName(mat));
        sb.AppendLine($"        public const string {constName} = \"{mat.ToUpperInvariant()}\";");
    }
    
    sb.AppendLine("    }");
    sb.AppendLine("}");
    
    var filePath = Path.Combine(outputDir, $"{className}.cs");
    File.WriteAllText(filePath, sb.ToString());
}

Console.WriteLine($"Wrote {grouped.Count()} files to {outputDir}");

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