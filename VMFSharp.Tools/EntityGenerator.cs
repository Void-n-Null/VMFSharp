using System.Text;
using System.Text.RegularExpressions;

namespace VMFSharp.Tools;

/// <summary>
/// Generates C# entity classes from FGD data
/// </summary>
public class EntityGenerator
{
    private readonly FgdFile _fgd;
    private readonly Dictionary<string, string> _enumNameMap = new();
    private readonly Dictionary<string, List<FgdChoice>> _sharedEnums = new();
    private int _nextEnumId = 1;

    public EntityGenerator(FgdFile fgd)
    {
        _fgd = fgd;
        IdentifySharedEnums();
    }

    /// <summary>
    /// Identifies enums that should be shared across entities (e.g., TeamNum)
    /// </summary>
    private void IdentifySharedEnums()
    {
        var choicesBySignature = new Dictionary<string, (string Name, List<FgdChoice> Choices)>();

        // Collect all choice properties from all entities
        foreach (var entity in _fgd.EntityClasses.Values)
        {
            foreach (var prop in entity.AllProperties.Where(p => p.Type == "choices" && p.Choices.Count > 0))
            {
                var signature = GetChoiceSignature(prop.Choices);
                var enumName = GetEnumNameForProperty(prop.Name, prop.DisplayName);

                if (!choicesBySignature.ContainsKey(signature))
                {
                    choicesBySignature[signature] = (enumName, prop.Choices);
                }
            }
        }

        // Store shared enums
        foreach (var kvp in choicesBySignature)
        {
            _sharedEnums[kvp.Key] = kvp.Value.Choices;
            _enumNameMap[kvp.Key] = kvp.Value.Name;
        }
    }

    private string GetChoiceSignature(List<FgdChoice> choices)
    {
        return string.Join("|", choices.OrderBy(c => c.Value).Select(c => $"{c.Value}:{c.DisplayName}"));
    }

    private string GetEnumNameForProperty(string propName, string displayName)
    {
        // Common known enum mappings
        var knownEnums = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["TeamNum"] = "Team",
            ["team"] = "Team",
            ["team_number"] = "Team",
            ["tfclass"] = "TFClass",
            ["bot_class"] = "TFClass",
            ["class"] = "TFClass",
            ["GameType"] = "GameType",
            ["condition"] = "TFCondition",
            ["weaponSlot"] = "WeaponSlot",
            ["defaultupgrade"] = "UpgradeLevel",
            ["teleporterType"] = "TeleporterType",
            ["SpawnMode"] = "SpawnMode",
            ["hud_type"] = "HudType",
            ["difficulty"] = "BotDifficulty",
            ["type"] = "RobotType",
            ["holiday_type"] = "HolidayType",
        };

        if (knownEnums.TryGetValue(propName, out var name))
            return name;

        // Generate a name from the property name
        return ToPascalCase(propName);
    }

    public string GenerateEnumsFile()
    {
        var sb = new StringBuilder();
        sb.AppendLine("// Auto-generated from FGD file");
        sb.AppendLine("namespace VMFSharp.Entities;");
        sb.AppendLine();

        var generatedEnums = new HashSet<string>();

        foreach (var kvp in _sharedEnums)
        {
            var enumName = _enumNameMap[kvp.Key];
            if (generatedEnums.Contains(enumName))
            {
                enumName = $"{enumName}_{_nextEnumId++}";
                _enumNameMap[kvp.Key] = enumName;
            }
            generatedEnums.Add(enumName);

            sb.AppendLine($"/// <summary>");
            sb.AppendLine($"/// FGD choices enum");
            sb.AppendLine($"/// </summary>");
            sb.AppendLine($"public enum {enumName}");
            sb.AppendLine("{");

            var usedNames = new HashSet<string>();
            foreach (var choice in kvp.Value)
            {
                var memberName = SanitizeEnumMember(choice.DisplayName, choice.Value);
                if (usedNames.Contains(memberName))
                    memberName = $"{memberName}_{choice.Value.Replace("-", "Neg").Replace(" ", "_")}";
                usedNames.Add(memberName);

                if (!string.IsNullOrEmpty(choice.DisplayName))
                    sb.AppendLine($"    /// <summary>{EscapeXml(choice.DisplayName)}</summary>");
                sb.AppendLine($"    {memberName} = {ParseChoiceValue(choice.Value)},");
            }

            sb.AppendLine("}");
            sb.AppendLine();
        }

        return sb.ToString();
    }

    public string GenerateEntityBaseFile()
    {
        var sb = new StringBuilder();
        sb.AppendLine("// Auto-generated from FGD file");
        sb.AppendLine("using System.Numerics;");
        sb.AppendLine("using System.Text;");
        sb.AppendLine();
        sb.AppendLine("namespace VMFSharp.Entities;");
        sb.AppendLine();

        // Base entity class
        sb.AppendLine("/// <summary>");
        sb.AppendLine("/// Base class for all VMF entities");
        sb.AppendLine("/// </summary>");
        sb.AppendLine("public abstract class Entity");
        sb.AppendLine("{");
        sb.AppendLine("    private static int _nextId = 1;");
        sb.AppendLine();
        sb.AppendLine("    /// <summary>Unique entity ID</summary>");
        sb.AppendLine("    public int Id { get; set; }");
        sb.AppendLine();
        sb.AppendLine("    /// <summary>Entity class name</summary>");
        sb.AppendLine("    public abstract string ClassName { get; }");
        sb.AppendLine();
        sb.AppendLine("    /// <summary>Entity position in world space</summary>");
        sb.AppendLine("    public Vector3 Origin { get; set; }");
        sb.AppendLine();
        sb.AppendLine("    /// <summary>Entity rotation (pitch, yaw, roll)</summary>");
        sb.AppendLine("    public Vector3 Angles { get; set; }");
        sb.AppendLine();
        sb.AppendLine("    /// <summary>Entity targetname for I/O system</summary>");
        sb.AppendLine("    public string? Targetname { get; set; }");
        sb.AppendLine();
        sb.AppendLine("    /// <summary>I/O connections</summary>");
        sb.AppendLine("    public List<EntityConnection> Connections { get; } = new();");
        sb.AppendLine();
        sb.AppendLine("    /// <summary>Additional custom key-value pairs</summary>");
        sb.AppendLine("    public Dictionary<string, string> CustomProperties { get; } = new();");
        sb.AppendLine();
        sb.AppendLine("    protected Entity()");
        sb.AppendLine("    {");
        sb.AppendLine("        Id = _nextId++;");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    protected Entity(Vector3 origin) : this()");
        sb.AppendLine("    {");
        sb.AppendLine("        Origin = origin;");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    /// <summary>");
        sb.AppendLine("    /// Resets the entity ID counter (use when starting a new map)");
        sb.AppendLine("    /// </summary>");
        sb.AppendLine("    public static void ResetIdCounter() => _nextId = 1;");
        sb.AppendLine();
        sb.AppendLine("    /// <summary>");
        sb.AppendLine("    /// Serializes the entity to VMF format");
        sb.AppendLine("    /// </summary>");
        sb.AppendLine("    public virtual string ToVmf(string indent = \"\")");
        sb.AppendLine("    {");
        sb.AppendLine("        var sb = new StringBuilder();");
        sb.AppendLine("        sb.AppendLine($\"{indent}entity\");");
        sb.AppendLine("        sb.AppendLine($\"{indent}{{\");");
        sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"id\\\" \\\"{Id}\\\"\");");
        sb.AppendLine("        sb.AppendLine($\"{indent}\\t\\\"classname\\\" \\\"{ClassName}\\\"\");");
        sb.AppendLine("        ");
        sb.AppendLine("        // Write origin if not zero");
        sb.AppendLine("        if (Origin != Vector3.Zero)");
        sb.AppendLine("            sb.AppendLine($\"{indent}\\t\\\"origin\\\" \\\"{Origin.X} {Origin.Y} {Origin.Z}\\\"\");");
        sb.AppendLine("        ");
        sb.AppendLine("        // Write angles if not zero");
        sb.AppendLine("        if (Angles != Vector3.Zero)");
        sb.AppendLine("            sb.AppendLine($\"{indent}\\t\\\"angles\\\" \\\"{Angles.X} {Angles.Y} {Angles.Z}\\\"\");");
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
        sb.AppendLine();
        sb.AppendLine("    /// <summary>");
        sb.AppendLine("    /// Override to write entity-specific properties");
        sb.AppendLine("    /// </summary>");
        sb.AppendLine("    protected virtual void WriteProperties(StringBuilder sb, string indent) { }");
        sb.AppendLine();
        sb.AppendLine("    protected static void WriteProperty(StringBuilder sb, string indent, string name, string? value)");
        sb.AppendLine("    {");
        sb.AppendLine("        if (!string.IsNullOrEmpty(value))");
        sb.AppendLine("            sb.AppendLine($\"{indent}\\\"{name}\\\" \\\"{value}\\\"\");");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    protected static void WriteProperty(StringBuilder sb, string indent, string name, int value, int? defaultValue = null)");
        sb.AppendLine("    {");
        sb.AppendLine("        if (defaultValue == null || value != defaultValue)");
        sb.AppendLine("            sb.AppendLine($\"{indent}\\\"{name}\\\" \\\"{value}\\\"\");");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    protected static void WriteProperty(StringBuilder sb, string indent, string name, float value, float? defaultValue = null)");
        sb.AppendLine("    {");
        sb.AppendLine("        if (defaultValue == null || Math.Abs(value - defaultValue.Value) > 0.0001f)");
        sb.AppendLine("            sb.AppendLine($\"{indent}\\\"{name}\\\" \\\"{value}\\\"\");");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    protected static void WriteProperty(StringBuilder sb, string indent, string name, bool value, bool defaultValue = false)");
        sb.AppendLine("    {");
        sb.AppendLine("        if (value != defaultValue)");
        sb.AppendLine("            sb.AppendLine($\"{indent}\\\"{name}\\\" \\\"{(value ? 1 : 0)}\\\"\");");
        sb.AppendLine("    }");
        sb.AppendLine();
        sb.AppendLine("    protected static void WriteProperty<T>(StringBuilder sb, string indent, string name, T value, T? defaultValue = default) where T : struct, Enum");
        sb.AppendLine("    {");
        sb.AppendLine("        if (defaultValue == null || !EqualityComparer<T>.Default.Equals(value, defaultValue.Value))");
        sb.AppendLine("            sb.AppendLine($\"{indent}\\\"{name}\\\" \\\"{Convert.ToInt32(value)}\\\"\");");
        sb.AppendLine("    }");
        sb.AppendLine("}");
        sb.AppendLine();

        // EntityConnection class
        sb.AppendLine("/// <summary>");
        sb.AppendLine("/// Represents an I/O connection between entities");
        sb.AppendLine("/// </summary>");
        sb.AppendLine("public class EntityConnection");
        sb.AppendLine("{");
        sb.AppendLine("    public string OutputName { get; set; } = \"\";");
        sb.AppendLine("    public string TargetEntity { get; set; } = \"\";");
        sb.AppendLine("    public string InputName { get; set; } = \"\";");
        sb.AppendLine("    public string Parameter { get; set; } = \"\";");
        sb.AppendLine("    public float Delay { get; set; }");
        sb.AppendLine("    public int FireOnce { get; set; } = -1;");
        sb.AppendLine();
        sb.AppendLine("    public EntityConnection() { }");
        sb.AppendLine();
        sb.AppendLine("    public EntityConnection(string output, string target, string input, string parameter = \"\", float delay = 0, bool fireOnce = false)");
        sb.AppendLine("    {");
        sb.AppendLine("        OutputName = output;");
        sb.AppendLine("        TargetEntity = target;");
        sb.AppendLine("        InputName = input;");
        sb.AppendLine("        Parameter = parameter;");
        sb.AppendLine("        Delay = delay;");
        sb.AppendLine("        FireOnce = fireOnce ? 1 : -1;");
        sb.AppendLine("    }");
        sb.AppendLine("}");

        return sb.ToString();
    }

    public string GenerateEntityFile(FgdEntityClass entity)
    {
        var sb = new StringBuilder();
        var className = ToPascalCase(entity.ClassName);

        sb.AppendLine("// Auto-generated from FGD file");
        sb.AppendLine("using System.Numerics;");
        sb.AppendLine("using System.Text;");
        sb.AppendLine("using VMFSharp;");
        sb.AppendLine();
        sb.AppendLine("namespace VMFSharp.Entities;");
        sb.AppendLine();

        // Class documentation
        sb.AppendLine("/// <summary>");
        if (!string.IsNullOrEmpty(entity.Description))
            sb.AppendLine($"/// {EscapeXml(entity.Description)}");
        else
            sb.AppendLine($"/// {entity.ClassName} entity");
        sb.AppendLine("/// </summary>");

        // Determine base class
        var baseClass = entity.EntityType == FgdEntityType.Solid ? "BrushEntity" : "Entity";
        sb.AppendLine($"public partial class {className} : {baseClass}");
        sb.AppendLine("{");

        // ClassName property
        sb.AppendLine($"    /// <inheritdoc/>");
        sb.AppendLine($"    public override string ClassName => \"{entity.ClassName}\";");
        sb.AppendLine();

        // Generate properties
        var allProps = entity.AllProperties.ToList();
        var writtenProps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        
        // Skip common properties that are in base class or handled separately
        var skipProps = new HashSet<string>(StringComparer.OrdinalIgnoreCase) 
        { 
            "origin", "angles", "targetname", "classname", "spawnflags"
        };

        foreach (var prop in allProps)
        {
            if (skipProps.Contains(prop.Name) || writtenProps.Contains(prop.Name))
                continue;
            writtenProps.Add(prop.Name);

            var propName = ToPascalCase(prop.Name);
            var (propType, defaultValue) = GetCSharpType(prop);

            // Property documentation
            sb.AppendLine($"    /// <summary>");
            if (!string.IsNullOrEmpty(prop.Description))
                sb.AppendLine($"    /// {EscapeXml(prop.Description)}");
            else if (!string.IsNullOrEmpty(prop.DisplayName))
                sb.AppendLine($"    /// {EscapeXml(prop.DisplayName)}");
            else
                sb.AppendLine($"    /// {prop.Name}");
            sb.AppendLine($"    /// </summary>");

            sb.AppendLine($"    public {propType} {propName} {{ get; set; }}{defaultValue}");
            sb.AppendLine();
        }

        // Generate spawnflags property if entity has flags
        if (entity.SpawnFlags.Count > 0)
        {
            sb.AppendLine($"    /// <summary>Spawn flags</summary>");
            sb.AppendLine($"    public int SpawnFlags {{ get; set; }}");
            sb.AppendLine();

            // Generate flag helper properties
            foreach (var flag in entity.SpawnFlags)
            {
                var flagName = SanitizeEnumMember(flag.DisplayName, flag.Bit.ToString());
                sb.AppendLine($"    /// <summary>{EscapeXml(flag.DisplayName)}</summary>");
                sb.AppendLine($"    public bool {flagName}");
                sb.AppendLine($"    {{");
                sb.AppendLine($"        get => (SpawnFlags & {flag.Bit}) != 0;");
                sb.AppendLine($"        set => SpawnFlags = value ? SpawnFlags | {flag.Bit} : SpawnFlags & ~{flag.Bit};");
                sb.AppendLine($"    }}");
                sb.AppendLine();
            }
        }

        // Generate constructors
        GenerateConstructors(sb, entity, className, allProps);

        // Generate WriteProperties method
        GenerateWriteProperties(sb, allProps, entity.SpawnFlags, skipProps);

        sb.AppendLine("}");

        return sb.ToString();
    }

    private void GenerateConstructors(StringBuilder sb, FgdEntityClass entity, string className, List<FgdProperty> allProps)
    {
        // Default constructor
        sb.AppendLine($"    /// <summary>Creates a new {className}</summary>");
        sb.AppendLine($"    public {className}() {{ }}");
        sb.AppendLine();

        // Constructor with position
        sb.AppendLine($"    /// <summary>Creates a new {className} at the specified position</summary>");
        sb.AppendLine($"    public {className}(Vector3 origin) : base(origin) {{ }}");
        sb.AppendLine();

        // Find TeamNum property for team-based constructor
        var teamProp = allProps.FirstOrDefault(p => 
            p.Name.Equals("TeamNum", StringComparison.OrdinalIgnoreCase) || 
            p.Name.Equals("team", StringComparison.OrdinalIgnoreCase));

        if (teamProp != null)
        {
            var teamPropName = ToPascalCase(teamProp.Name);
            var (teamType, _) = GetCSharpType(teamProp);
            
            sb.AppendLine($"    /// <summary>Creates a new {className} at the specified position with team</summary>");
            sb.AppendLine($"    public {className}(Vector3 origin, {teamType} team) : base(origin)");
            sb.AppendLine($"    {{");
            sb.AppendLine($"        {teamPropName} = team;");
            sb.AppendLine($"    }}");
            sb.AppendLine();
        }

        // Special constructor for entities with control points
        var cpProp = allProps.FirstOrDefault(p => 
            p.Name.Equals("controlpoint", StringComparison.OrdinalIgnoreCase));

        if (cpProp != null && teamProp != null)
        {
            var teamPropName = ToPascalCase(teamProp.Name);
            var (teamType, _) = GetCSharpType(teamProp);
            
            sb.AppendLine($"    /// <summary>Creates a new {className} with position, team, and control point</summary>");
            sb.AppendLine($"    public {className}(Vector3 origin, {teamType} team, string? controlPoint) : base(origin)");
            sb.AppendLine($"    {{");
            sb.AppendLine($"        {teamPropName} = team;");
            sb.AppendLine($"        Controlpoint = controlPoint;");
            sb.AppendLine($"    }}");
            sb.AppendLine();
        }
    }

    private void GenerateWriteProperties(StringBuilder sb, List<FgdProperty> allProps, List<FgdSpawnFlag> spawnFlags, HashSet<string> skipProps)
    {
        sb.AppendLine($"    /// <inheritdoc/>");
        sb.AppendLine($"    protected override void WriteProperties(StringBuilder sb, string indent)");
        sb.AppendLine($"    {{");
        sb.AppendLine($"        base.WriteProperties(sb, indent);");

        var writtenProps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var prop in allProps)
        {
            if (skipProps.Contains(prop.Name) || writtenProps.Contains(prop.Name))
                continue;
            writtenProps.Add(prop.Name);

            var propName = ToPascalCase(prop.Name);
            var defaultVal = GetDefaultValueForWrite(prop);

            switch (prop.Type)
            {
                case "choices":
                    sb.AppendLine($"        WriteProperty(sb, indent, \"{prop.Name}\", {propName}{defaultVal});");
                    break;
                case "integer":
                    sb.AppendLine($"        WriteProperty(sb, indent, \"{prop.Name}\", {propName}{defaultVal});");
                    break;
                case "float":
                    sb.AppendLine($"        WriteProperty(sb, indent, \"{prop.Name}\", {propName}{defaultVal});");
                    break;
                case "color255":
                    sb.AppendLine($"        WriteProperty(sb, indent, \"{prop.Name}\", {propName}.ToVmfString());");
                    break;
                case "string":
                case "target_destination":
                case "target_source":
                case "sound":
                case "studio":
                case "material":
                case "filterclass":
                default:
                    sb.AppendLine($"        WriteProperty(sb, indent, \"{prop.Name}\", {propName});");
                    break;
            }
        }

        if (spawnFlags.Count > 0)
        {
            sb.AppendLine($"        if (SpawnFlags != 0)");
            sb.AppendLine($"            WriteProperty(sb, indent, \"spawnflags\", SpawnFlags);");
        }

        sb.AppendLine($"    }}");
    }

    private (string Type, string DefaultValue) GetCSharpType(FgdProperty prop)
    {
        switch (prop.Type)
        {
            case "choices":
                if (prop.Choices.Count > 0)
                {
                    var signature = GetChoiceSignature(prop.Choices);
                    if (_enumNameMap.TryGetValue(signature, out var enumName))
                    {
                        var defaultMember = GetDefaultEnumMember(prop, enumName);
                        return (enumName, $" = {enumName}.{defaultMember};");
                    }
                }
                return ("int", GetDefaultValue(prop, "0"));

            case "integer":
                return ("int", GetDefaultValue(prop, "0"));

            case "float":
                var floatDefault = GetDefaultValue(prop, "0");
                if (!floatDefault.Contains("f") && floatDefault != "")
                    floatDefault = floatDefault.TrimEnd(';') + "f;";
                return ("float", floatDefault);

            case "color255":
                return ("SourceColor", GetColorDefaultValue(prop));

            case "string":
            case "target_destination":
            case "target_source":
            case "sound":
            case "studio":
            case "material":
            case "filterclass":
                return ("string?", GetDefaultValue(prop, null));

            case "flags":
                return ("int", " = 0;");

            default:
                return ("string?", GetDefaultValue(prop, null));
        }
    }

    private string GetColorDefaultValue(FgdProperty prop)
    {
        if (string.IsNullOrEmpty(prop.DefaultValue))
            return " = SourceColor.White();";

        var parts = prop.DefaultValue.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 3)
            return " = SourceColor.White();";

        var r = parts[0];
        var g = parts[1];
        var b = parts[2];

        // Check for HDR default (-1 -1 -1 scale)
        if (r == "-1" && g == "-1" && b == "-1")
        {
            var scale = parts.Length >= 4 ? parts[3] : "1";
            return $" = new SourceColor(255, 255, 255, {scale}); // HDR: use base color";
        }

        if (parts.Length >= 4)
        {
            var brightness = parts[3];
            return $" = new SourceColor({r}, {g}, {b}, {brightness});";
        }
        else
        {
            return $" = new SourceColor({r}, {g}, {b});";
        }
    }

    private string GetDefaultValue(FgdProperty prop, string? fallback)
    {
        if (string.IsNullOrEmpty(prop.DefaultValue))
            return fallback != null ? $" = {fallback};" : "";

        // Handle string defaults - any type that's a string needs quoted default
        if (prop.Type == "string" || prop.Type == "target_destination" || 
            prop.Type == "target_source" || prop.Type == "sound" ||
            prop.Type == "studio" || prop.Type == "material" || prop.Type == "filterclass")
        {
            return $" = \"{prop.DefaultValue}\";";
        }

        // Check if value contains spaces (like color values) - these need to be strings
        if (prop.DefaultValue.Contains(' '))
        {
            return $" = \"{prop.DefaultValue}\";";
        }

        return $" = {prop.DefaultValue};";
    }

    private string GetDefaultEnumMember(FgdProperty prop, string enumName)
    {
        var defaultValue = prop.DefaultValue;
        if (string.IsNullOrEmpty(defaultValue))
            defaultValue = prop.Choices.FirstOrDefault()?.Value ?? "0";

        var choice = prop.Choices.FirstOrDefault(c => c.Value == defaultValue);
        if (choice != null)
            return SanitizeEnumMember(choice.DisplayName, choice.Value);

        return prop.Choices.FirstOrDefault() != null 
            ? SanitizeEnumMember(prop.Choices[0].DisplayName, prop.Choices[0].Value)
            : "Unknown";
    }

    private string GetDefaultValueForWrite(FgdProperty prop)
    {
        if (string.IsNullOrEmpty(prop.DefaultValue))
            return "";

        switch (prop.Type)
        {
            case "choices":
                var signature = GetChoiceSignature(prop.Choices);
                if (_enumNameMap.TryGetValue(signature, out var enumName))
                {
                    var defaultMember = GetDefaultEnumMember(prop, enumName);
                    return $", {enumName}.{defaultMember}";
                }
                return $", {prop.DefaultValue}";

            case "integer":
                return $", {prop.DefaultValue}";

            case "float":
                var val = prop.DefaultValue;
                if (!val.EndsWith("f"))
                    val += "f";
                return $", {val}";

            default:
                return "";
        }
    }

    private string SanitizeEnumMember(string displayName, string value)
    {
        if (string.IsNullOrEmpty(displayName))
            displayName = $"Value_{value}";

        var result = new StringBuilder();
        bool capitalizeNext = true;

        foreach (var c in displayName)
        {
            if (char.IsLetterOrDigit(c))
            {
                result.Append(capitalizeNext ? char.ToUpper(c) : c);
                capitalizeNext = false;
            }
            else if (c == '_')
            {
                result.Append('_');
                capitalizeNext = true;
            }
            else
            {
                capitalizeNext = true;
            }
        }

        var name = result.ToString();
        if (name.Length == 0 || char.IsDigit(name[0]))
            name = "_" + name;

        // Handle reserved keywords
        var reserved = new[] { "None", "Default", "Any", "All" };
        return name;
    }

    private string ToPascalCase(string name)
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

    private string ParseChoiceValue(string value)
    {
        // Handle negative values
        if (int.TryParse(value, out var intVal))
            return intVal.ToString();
        
        // Handle string enum values (quote them)
        return $"0 /* {value} */";
    }

    private string EscapeXml(string text)
    {
        return text
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;")
            .Replace("\"", "&quot;");
    }
}
