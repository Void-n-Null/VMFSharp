// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Base class for all VMF entities
/// </summary>
public abstract class Entity
{
    private static int _nextId = 1;

    /// <summary>Unique entity ID</summary>
    public int Id { get; set; }

    /// <summary>Entity class name</summary>
    public abstract string ClassName { get; }

    /// <summary>Entity position in world space</summary>
    public Vector3 Origin { get; set; }

    /// <summary>Entity rotation (pitch, yaw, roll)</summary>
    public Vector3 Angles { get; set; }

    /// <summary>Entity targetname for I/O system</summary>
    public string? Targetname { get; set; }

    /// <summary>I/O connections</summary>
    public List<EntityConnection> Connections { get; } = new();

    /// <summary>Additional custom key-value pairs</summary>
    public Dictionary<string, string> CustomProperties { get; } = new();

    protected Entity()
    {
        Id = _nextId++;
    }

    protected Entity(Vector3 origin) : this()
    {
        Origin = origin;
    }

    /// <summary>
    /// Resets the entity ID counter (use when starting a new map)
    /// </summary>
    public static void ResetIdCounter() => _nextId = 1;

    /// <summary>
    /// Serializes the entity to VMF format
    /// </summary>
    public virtual string ToVmf(string indent = "")
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{indent}entity");
        sb.AppendLine($"{indent}{{");
        sb.AppendLine($"{indent}\t\"id\" \"{Id}\"");
        sb.AppendLine($"{indent}\t\"classname\" \"{ClassName}\"");
        
        // Write origin if not zero
        if (Origin != Vector3.Zero)
            sb.AppendLine($"{indent}\t\"origin\" \"{Origin.X} {Origin.Y} {Origin.Z}\"");
        
        // Write angles if not zero
        if (Angles != Vector3.Zero)
            sb.AppendLine($"{indent}\t\"angles\" \"{Angles.X} {Angles.Y} {Angles.Z}\"");
        
        // Write targetname if set
        if (!string.IsNullOrEmpty(Targetname))
            sb.AppendLine($"{indent}\t\"targetname\" \"{Targetname}\"");
        
        // Write entity-specific properties
        WriteProperties(sb, indent + "\t");
        
        // Write custom properties
        foreach (var kvp in CustomProperties)
            sb.AppendLine($"{indent}\t\"{kvp.Key}\" \"{kvp.Value}\"");
        
        // Write connections if any
        if (Connections.Count > 0)
        {
            sb.AppendLine($"{indent}\tconnections");
            sb.AppendLine($"{indent}\t{{");
            foreach (var conn in Connections)
                sb.AppendLine($"{indent}\t\t\"{conn.OutputName}\" \"{conn.TargetEntity},{conn.InputName},{conn.Parameter},{conn.Delay},{conn.FireOnce}\"");
            sb.AppendLine($"{indent}\t}}");
        }
        
        sb.AppendLine($"{indent}}}");
        return sb.ToString();
    }

    /// <summary>
    /// Override to write entity-specific properties
    /// </summary>
    protected virtual void WriteProperties(StringBuilder sb, string indent) { }

    protected static void WriteProperty(StringBuilder sb, string indent, string name, string? value)
    {
        if (!string.IsNullOrEmpty(value))
            sb.AppendLine($"{indent}\"{name}\" \"{value}\"");
    }

    protected static void WriteProperty(StringBuilder sb, string indent, string name, int value, int? defaultValue = null)
    {
        if (defaultValue == null || value != defaultValue)
            sb.AppendLine($"{indent}\"{name}\" \"{value}\"");
    }

    protected static void WriteProperty(StringBuilder sb, string indent, string name, float value, float? defaultValue = null)
    {
        if (defaultValue == null || Math.Abs(value - defaultValue.Value) > 0.0001f)
            sb.AppendLine($"{indent}\"{name}\" \"{value}\"");
    }

    protected static void WriteProperty(StringBuilder sb, string indent, string name, bool value, bool defaultValue = false)
    {
        if (value != defaultValue)
            sb.AppendLine($"{indent}\"{name}\" \"{(value ? 1 : 0)}\"");
    }

    protected static void WriteProperty<T>(StringBuilder sb, string indent, string name, T value, T? defaultValue = default) where T : struct, Enum
    {
        if (defaultValue == null || !EqualityComparer<T>.Default.Equals(value, defaultValue.Value))
            sb.AppendLine($"{indent}\"{name}\" \"{Convert.ToInt32(value)}\"");
    }
}

/// <summary>
/// Represents an I/O connection between entities
/// </summary>
public class EntityConnection
{
    public string OutputName { get; set; } = "";
    public string TargetEntity { get; set; } = "";
    public string InputName { get; set; } = "";
    public string Parameter { get; set; } = "";
    public float Delay { get; set; }
    public int FireOnce { get; set; } = -1;

    public EntityConnection() { }

    public EntityConnection(string output, string target, string input, string parameter = "", float delay = 0, bool fireOnce = false)
    {
        OutputName = output;
        TargetEntity = target;
        InputName = input;
        Parameter = parameter;
        Delay = delay;
        FireOnce = fireOnce ? 1 : -1;
    }
}

/// <summary>
/// Generic entity for classnames not in the FGD (e.g., light_environment)
/// </summary>
public class GenericEntity : Entity
{
    private readonly string _className;

    public override string ClassName => _className;

    public GenericEntity(string className) => _className = className;

    public GenericEntity(string className, Vector3 origin) : base(origin) => _className = className;

    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        // CustomProperties are written by base class
    }
}
