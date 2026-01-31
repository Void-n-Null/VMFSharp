using System.Text.RegularExpressions;

namespace VMFSharp.Tools;

/// <summary>
/// Parses Valve FGD (Forge Game Data) files used by Hammer Editor
/// </summary>
public class FgdParser
{
    public FgdFile Parse(string content)
    {
        var fgd = new FgdFile();
        var lines = PreprocessContent(content);
        var position = 0;

        while (position < lines.Length)
        {
            SkipWhitespace(lines, ref position);
            if (position >= lines.Length) break;

            if (lines[position] == '@')
            {
                var directive = ParseDirective(lines, ref position);
                if (directive != null)
                {
                    switch (directive)
                    {
                        case FgdBaseClass bc:
                            fgd.BaseClasses[bc.Name] = bc;
                            break;
                        case FgdEntityClass ec:
                            fgd.EntityClasses[ec.ClassName] = ec;
                            break;
                    }
                }
            }
            else
            {
                position++;
            }
        }

        // Resolve base class inheritance
        ResolveInheritance(fgd);

        return fgd;
    }

    private string PreprocessContent(string content)
    {
        // Remove single-line comments
        content = Regex.Replace(content, @"//[^\n]*", "");
        // Normalize line endings
        content = content.Replace("\r\n", "\n").Replace("\r", "\n");
        return content;
    }

    private void SkipWhitespace(string content, ref int pos)
    {
        while (pos < content.Length && char.IsWhiteSpace(content[pos]))
            pos++;
    }

    private string ReadWord(string content, ref int pos)
    {
        SkipWhitespace(content, ref pos);
        var start = pos;
        while (pos < content.Length && (char.IsLetterOrDigit(content[pos]) || content[pos] == '_'))
            pos++;
        return content[start..pos];
    }

    private string ReadUntil(string content, ref int pos, params char[] chars)
    {
        var start = pos;
        while (pos < content.Length && !chars.Contains(content[pos]))
            pos++;
        return content[start..pos].Trim();
    }

    private string ReadQuotedString(string content, ref int pos)
    {
        SkipWhitespace(content, ref pos);
        if (pos >= content.Length || content[pos] != '"')
            return "";
        pos++; // skip opening quote
        var start = pos;
        while (pos < content.Length && content[pos] != '"')
        {
            if (content[pos] == '\\' && pos + 1 < content.Length)
                pos++; // skip escape
            pos++;
        }
        var result = content[start..pos];
        if (pos < content.Length) pos++; // skip closing quote
        return result;
    }

    private object? ParseDirective(string content, ref int pos)
    {
        pos++; // skip @
        var directiveType = ReadWord(content, ref pos);

        return directiveType.ToLowerInvariant() switch
        {
            "baseclass" => ParseBaseClass(content, ref pos),
            "pointclass" => ParseEntityClass(content, ref pos, FgdEntityType.Point),
            "solidclass" => ParseEntityClass(content, ref pos, FgdEntityType.Solid),
            "filterclass" => ParseEntityClass(content, ref pos, FgdEntityType.Filter),
            "npcclass" => ParseEntityClass(content, ref pos, FgdEntityType.Npc),
            "keyframeclass" => ParseEntityClass(content, ref pos, FgdEntityType.Keyframe),
            "moveclass" => ParseEntityClass(content, ref pos, FgdEntityType.Move),
            _ => SkipToNextDirective(content, ref pos)
        };
    }

    private FgdBaseClass ParseBaseClass(string content, ref int pos)
    {
        SkipWhitespace(content, ref pos);

        var baseClass = new FgdBaseClass();

        // Parse options like base(X, Y), color(...) before the = sign
        while (pos < content.Length && content[pos] != '=' && content[pos] != '[')
        {
            var optionName = ReadWord(content, ref pos);
            if (string.IsNullOrEmpty(optionName)) break;

            SkipWhitespace(content, ref pos);
            if (pos < content.Length && content[pos] == '(')
            {
                pos++;
                var optionValue = ReadUntil(content, ref pos, ')');
                pos++; // skip )

                // Handle base class inheritance for @BaseClass
                if (optionName.Equals("base", StringComparison.OrdinalIgnoreCase))
                {
                    baseClass.InheritsFrom.AddRange(optionValue.Split(',').Select(s => s.Trim()));
                }
            }
            SkipWhitespace(content, ref pos);
        }

        // Get the class name after '='
        if (pos < content.Length && content[pos] == '=')
        {
            pos++;
            baseClass.Name = ReadWord(content, ref pos);
        }

        // Skip optional description after ':'
        SkipWhitespace(content, ref pos);
        if (pos < content.Length && content[pos] == ':')
        {
            pos++;
            SkipWhitespace(content, ref pos);
            if (pos < content.Length && content[pos] == '"')
            {
                ReadQuotedString(content, ref pos);
            }
        }

        // Parse the body
        SkipWhitespace(content, ref pos);
        if (pos < content.Length && content[pos] == '[')
        {
            ParseClassBody(content, ref pos, baseClass.Properties, baseClass.Inputs, baseClass.Outputs, baseClass.SpawnFlags);
        }

        return baseClass;
    }

    private FgdEntityClass ParseEntityClass(string content, ref int pos, FgdEntityType entityType)
    {
        var entity = new FgdEntityClass { EntityType = entityType };

        SkipWhitespace(content, ref pos);

        // Parse class options like base(X, Y), studio("model.mdl"), etc.
        while (pos < content.Length && content[pos] != '=' && content[pos] != ':')
        {
            var optionName = ReadWord(content, ref pos);
            if (string.IsNullOrEmpty(optionName)) break;

            SkipWhitespace(content, ref pos);
            if (pos < content.Length && content[pos] == '(')
            {
                pos++;
                var optionValue = ReadUntil(content, ref pos, ')');
                pos++; // skip )

                switch (optionName.ToLowerInvariant())
                {
                    case "base":
                        entity.BaseClasses.AddRange(optionValue.Split(',').Select(s => s.Trim()));
                        break;
                    case "studio":
                    case "studioprop":
                        entity.StudioModel = optionValue.Trim('"');
                        break;
                    case "iconsprite":
                        entity.IconSprite = optionValue.Trim('"');
                        break;
                    case "sphere":
                        entity.SphereProperty = optionValue.Trim('"');
                        break;
                    case "color":
                        entity.EditorColor = optionValue;
                        break;
                }
            }
            SkipWhitespace(content, ref pos);
        }

        // Skip '=' and get class name
        if (pos < content.Length && content[pos] == '=')
        {
            pos++;
            entity.ClassName = ReadWord(content, ref pos);
        }

        // Skip optional description after ':'
        SkipWhitespace(content, ref pos);
        if (pos < content.Length && content[pos] == ':')
        {
            pos++;
            SkipWhitespace(content, ref pos);
            // Read description (may be multi-line with + concatenation)
            while (pos < content.Length)
            {
                SkipWhitespace(content, ref pos);
                if (pos < content.Length && content[pos] == '"')
                {
                    entity.Description += ReadQuotedString(content, ref pos);
                    SkipWhitespace(content, ref pos);
                    if (pos < content.Length && content[pos] == '+')
                    {
                        pos++;
                        entity.Description += " ";
                        continue;
                    }
                }
                break;
            }
        }

        // Parse body
        SkipWhitespace(content, ref pos);
        if (pos < content.Length && content[pos] == '[')
        {
            ParseClassBody(content, ref pos, entity.Properties, entity.Inputs, entity.Outputs, entity.SpawnFlags);
        }

        return entity;
    }

    private void ParseClassBody(string content, ref int pos, 
        List<FgdProperty> properties, 
        List<FgdInput> inputs, 
        List<FgdOutput> outputs,
        List<FgdSpawnFlag> spawnFlags)
    {
        pos++; // skip '['
        SkipWhitespace(content, ref pos);

        while (pos < content.Length && content[pos] != ']')
        {
            SkipWhitespace(content, ref pos);
            if (pos >= content.Length || content[pos] == ']') break;

            var identifier = ReadWord(content, ref pos);
            if (string.IsNullOrEmpty(identifier)) 
            {
                pos++;
                continue;
            }

            SkipWhitespace(content, ref pos);

            if (identifier.Equals("input", StringComparison.OrdinalIgnoreCase))
            {
                var input = ParseInput(content, ref pos);
                if (input != null) inputs.Add(input);
            }
            else if (identifier.Equals("output", StringComparison.OrdinalIgnoreCase))
            {
                var output = ParseOutput(content, ref pos);
                if (output != null) outputs.Add(output);
            }
            else if (pos < content.Length && content[pos] == '(')
            {
                var prop = ParseProperty(identifier, content, ref pos, spawnFlags);
                if (prop != null) properties.Add(prop);
            }
            else
            {
                // Skip to next line
                while (pos < content.Length && content[pos] != '\n' && content[pos] != ']')
                    pos++;
            }
        }

        if (pos < content.Length && content[pos] == ']')
            pos++;
    }

    private FgdProperty? ParseProperty(string name, string content, ref int pos, List<FgdSpawnFlag> spawnFlags)
    {
        if (pos >= content.Length || content[pos] != '(') return null;

        pos++; // skip '('
        var type = ReadUntil(content, ref pos, ')');
        pos++; // skip ')'

        var prop = new FgdProperty
        {
            Name = name,
            Type = type.ToLowerInvariant()
        };

        SkipWhitespace(content, ref pos);

        // Parse : display name : default : description
        if (pos < content.Length && content[pos] == ':')
        {
            pos++;
            SkipWhitespace(content, ref pos);
            if (pos < content.Length && content[pos] == '"')
                prop.DisplayName = ReadQuotedString(content, ref pos);
            else
                prop.DisplayName = ReadUntil(content, ref pos, ':', '[', '\n', '=');

            SkipWhitespace(content, ref pos);
        }

        if (pos < content.Length && content[pos] == ':')
        {
            pos++;
            SkipWhitespace(content, ref pos);
            if (pos < content.Length && content[pos] == '"')
                prop.DefaultValue = ReadQuotedString(content, ref pos);
            else
                prop.DefaultValue = ReadUntil(content, ref pos, ':', '[', '\n', '=').Trim();
            SkipWhitespace(content, ref pos);
        }

        if (pos < content.Length && content[pos] == ':')
        {
            pos++;
            SkipWhitespace(content, ref pos);
            if (pos < content.Length && content[pos] == '"')
                prop.Description = ReadQuotedString(content, ref pos);
            SkipWhitespace(content, ref pos);
        }

        // Parse choices or flags block
        if (pos < content.Length && content[pos] == '=')
        {
            pos++;
            SkipWhitespace(content, ref pos);
        }

        if (pos < content.Length && content[pos] == '[')
        {
            pos++;
            if (prop.Type == "choices")
            {
                ParseChoices(content, ref pos, prop.Choices);
            }
            else if (prop.Type == "flags")
            {
                ParseFlags(content, ref pos, spawnFlags);
            }
            else
            {
                // Skip unknown block
                var depth = 1;
                while (pos < content.Length && depth > 0)
                {
                    if (content[pos] == '[') depth++;
                    else if (content[pos] == ']') depth--;
                    pos++;
                }
            }
        }

        return prop;
    }

    private void ParseChoices(string content, ref int pos, List<FgdChoice> choices)
    {
        while (pos < content.Length && content[pos] != ']')
        {
            SkipWhitespace(content, ref pos);
            if (pos >= content.Length || content[pos] == ']') break;

            var choice = new FgdChoice();

            // Value can be integer or quoted string
            if (content[pos] == '"')
            {
                choice.Value = ReadQuotedString(content, ref pos);
            }
            else
            {
                choice.Value = ReadUntil(content, ref pos, ':', '\n', ']').Trim();
            }

            SkipWhitespace(content, ref pos);
            if (pos < content.Length && content[pos] == ':')
            {
                pos++;
                SkipWhitespace(content, ref pos);
                choice.DisplayName = ReadQuotedString(content, ref pos);
            }

            if (!string.IsNullOrEmpty(choice.Value))
                choices.Add(choice);

            // Skip to next line
            while (pos < content.Length && content[pos] != '\n' && content[pos] != ']')
                pos++;
        }

        if (pos < content.Length && content[pos] == ']')
            pos++;
    }

    private void ParseFlags(string content, ref int pos, List<FgdSpawnFlag> flags)
    {
        while (pos < content.Length && content[pos] != ']')
        {
            SkipWhitespace(content, ref pos);
            if (pos >= content.Length || content[pos] == ']') break;

            var flag = new FgdSpawnFlag();
            
            // Parse bit value
            var bitValue = ReadUntil(content, ref pos, ':', '\n', ']').Trim();
            if (int.TryParse(bitValue, out var bit))
                flag.Bit = bit;

            SkipWhitespace(content, ref pos);
            if (pos < content.Length && content[pos] == ':')
            {
                pos++;
                SkipWhitespace(content, ref pos);
                flag.DisplayName = ReadQuotedString(content, ref pos);
            }

            SkipWhitespace(content, ref pos);
            if (pos < content.Length && content[pos] == ':')
            {
                pos++;
                SkipWhitespace(content, ref pos);
                var defaultStr = ReadUntil(content, ref pos, '\n', ']').Trim();
                flag.DefaultOn = defaultStr == "1";
            }

            if (flag.Bit > 0 && !string.IsNullOrEmpty(flag.DisplayName))
                flags.Add(flag);

            // Skip to next line
            while (pos < content.Length && content[pos] != '\n' && content[pos] != ']')
                pos++;
        }

        if (pos < content.Length && content[pos] == ']')
            pos++;
    }

    private FgdInput? ParseInput(string content, ref int pos)
    {
        var input = new FgdInput();
        input.Name = ReadWord(content, ref pos);
        
        SkipWhitespace(content, ref pos);
        if (pos < content.Length && content[pos] == '(')
        {
            pos++;
            input.Type = ReadUntil(content, ref pos, ')');
            pos++;
        }

        SkipWhitespace(content, ref pos);
        if (pos < content.Length && content[pos] == ':')
        {
            pos++;
            SkipWhitespace(content, ref pos);
            input.Description = ReadQuotedString(content, ref pos);
        }

        return string.IsNullOrEmpty(input.Name) ? null : input;
    }

    private FgdOutput? ParseOutput(string content, ref int pos)
    {
        var output = new FgdOutput();
        output.Name = ReadWord(content, ref pos);
        
        SkipWhitespace(content, ref pos);
        if (pos < content.Length && content[pos] == '(')
        {
            pos++;
            output.Type = ReadUntil(content, ref pos, ')');
            pos++;
        }

        SkipWhitespace(content, ref pos);
        if (pos < content.Length && content[pos] == ':')
        {
            pos++;
            SkipWhitespace(content, ref pos);
            output.Description = ReadQuotedString(content, ref pos);
        }

        return string.IsNullOrEmpty(output.Name) ? null : output;
    }

    private object? SkipToNextDirective(string content, ref int pos)
    {
        // Skip everything until the next @ or end
        var depth = 0;
        while (pos < content.Length)
        {
            if (content[pos] == '[') depth++;
            else if (content[pos] == ']') depth--;
            else if (content[pos] == '@' && depth == 0) break;
            pos++;
        }
        return null;
    }

    private void ResolveInheritance(FgdFile fgd)
    {
        // First resolve base class to base class inheritance
        foreach (var baseClass in fgd.BaseClasses.Values)
        {
            var visited = new HashSet<string>();
            ResolveBaseClassInheritance(fgd, baseClass, visited);
        }

        // Then resolve entity to base class inheritance
        foreach (var entity in fgd.EntityClasses.Values)
        {
            var visited = new HashSet<string>();
            ResolveEntityInheritance(fgd, entity, visited);
        }
    }

    private void ResolveBaseClassInheritance(FgdFile fgd, FgdBaseClass baseClass, HashSet<string> visited)
    {
        foreach (var parentName in baseClass.InheritsFrom)
        {
            if (visited.Contains(parentName)) continue;
            visited.Add(parentName);

            if (fgd.BaseClasses.TryGetValue(parentName, out var parentClass))
            {
                // Recursively resolve parent's inheritance first
                ResolveBaseClassInheritance(fgd, parentClass, visited);

                // Copy properties from parent that don't already exist
                foreach (var prop in parentClass.Properties)
                {
                    if (!baseClass.Properties.Any(p => p.Name.Equals(prop.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        baseClass.Properties.Add(prop);
                    }
                }

                foreach (var input in parentClass.Inputs)
                {
                    if (!baseClass.Inputs.Any(i => i.Name.Equals(input.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        baseClass.Inputs.Add(input);
                    }
                }

                foreach (var output in parentClass.Outputs)
                {
                    if (!baseClass.Outputs.Any(o => o.Name.Equals(output.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        baseClass.Outputs.Add(output);
                    }
                }

                foreach (var flag in parentClass.SpawnFlags)
                {
                    if (!baseClass.SpawnFlags.Any(f => f.Bit == flag.Bit))
                    {
                        baseClass.SpawnFlags.Add(flag);
                    }
                }
            }
        }
    }

    private void ResolveEntityInheritance(FgdFile fgd, FgdEntityClass entity, HashSet<string> visited)
    {
        foreach (var baseName in entity.BaseClasses)
        {
            if (visited.Contains(baseName)) continue;
            visited.Add(baseName);

            if (fgd.BaseClasses.TryGetValue(baseName, out var baseClass))
            {
                // Copy properties that don't already exist
                foreach (var prop in baseClass.Properties)
                {
                    if (!entity.Properties.Any(p => p.Name.Equals(prop.Name, StringComparison.OrdinalIgnoreCase)) &&
                        !entity.InheritedProperties.Any(p => p.Name.Equals(prop.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        entity.InheritedProperties.Add(prop);
                    }
                }

                foreach (var input in baseClass.Inputs)
                {
                    if (!entity.Inputs.Any(i => i.Name.Equals(input.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        entity.Inputs.Add(input);
                    }
                }

                foreach (var output in baseClass.Outputs)
                {
                    if (!entity.Outputs.Any(o => o.Name.Equals(output.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        entity.Outputs.Add(output);
                    }
                }

                foreach (var flag in baseClass.SpawnFlags)
                {
                    if (!entity.SpawnFlags.Any(f => f.Bit == flag.Bit))
                    {
                        entity.SpawnFlags.Add(flag);
                    }
                }
            }
        }
    }
}

#region FGD Data Models

public class FgdFile
{
    public Dictionary<string, FgdBaseClass> BaseClasses { get; } = new();
    public Dictionary<string, FgdEntityClass> EntityClasses { get; } = new();
}

public class FgdBaseClass
{
    public string Name { get; set; } = "";
    public List<string> InheritsFrom { get; } = new();
    public List<FgdProperty> Properties { get; } = new();
    public List<FgdInput> Inputs { get; } = new();
    public List<FgdOutput> Outputs { get; } = new();
    public List<FgdSpawnFlag> SpawnFlags { get; } = new();
}

public enum FgdEntityType
{
    Point,
    Solid,
    Filter,
    Npc,
    Keyframe,
    Move
}

public class FgdEntityClass
{
    public FgdEntityType EntityType { get; set; }
    public string ClassName { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> BaseClasses { get; } = new();
    public string? StudioModel { get; set; }
    public string? IconSprite { get; set; }
    public string? SphereProperty { get; set; }
    public string? EditorColor { get; set; }
    public List<FgdProperty> Properties { get; } = new();
    public List<FgdProperty> InheritedProperties { get; } = new();
    public List<FgdInput> Inputs { get; } = new();
    public List<FgdOutput> Outputs { get; } = new();
    public List<FgdSpawnFlag> SpawnFlags { get; } = new();

    public IEnumerable<FgdProperty> AllProperties => Properties.Concat(InheritedProperties);
}

public class FgdProperty
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string DefaultValue { get; set; } = "";
    public string Description { get; set; } = "";
    public List<FgdChoice> Choices { get; } = new();
}

public class FgdChoice
{
    public string Value { get; set; } = "";
    public string DisplayName { get; set; } = "";
}

public class FgdSpawnFlag
{
    public int Bit { get; set; }
    public string DisplayName { get; set; } = "";
    public bool DefaultOn { get; set; }
}

public class FgdInput
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string Description { get; set; } = "";
}

public class FgdOutput
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string Description { get; set; } = "";
}

#endregion
