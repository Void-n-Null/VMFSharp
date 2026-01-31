// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Base class for brush-based (solid) entities
/// </summary>
public abstract class BrushEntity : Entity
{
    /// <summary>
    /// The solids that make up this brush entity.
    /// For solid entities, brushes are defined in the 'solid' sub-block.
    /// </summary>
    public List<BrushSolid> Solids { get; } = new();

    protected BrushEntity() { }

    protected BrushEntity(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    public override string ToVmf(string indent = "")
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{indent}entity");
        sb.AppendLine($"{indent}{{");
        sb.AppendLine($"{indent}\t\"id\" \"{Id}\"");
        sb.AppendLine($"{indent}\t\"classname\" \"{ClassName}\"");
        
        // Write targetname if set
        if (!string.IsNullOrEmpty(Targetname))
            sb.AppendLine($"{indent}\t\"targetname\" \"{Targetname}\"");
        
        // Write entity-specific properties
        WriteProperties(sb, indent + "\t");
        
        // Write custom properties
        foreach (var kvp in CustomProperties)
            sb.AppendLine($"{indent}\t\"{kvp.Key}\" \"{kvp.Value}\"");
        
        // Write solids
        foreach (var solid in Solids)
            sb.Append(solid.ToVmf(indent + "\t"));
        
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
}

/// <summary>
/// Represents a brush solid within a brush entity
/// </summary>
public class BrushSolid
{
    private static int _nextId = 1;

    public int Id { get; set; }
    public List<BrushSide> Sides { get; } = new();

    public BrushSolid()
    {
        Id = _nextId++;
    }

    public static void ResetIdCounter() => _nextId = 1;

    public string ToVmf(string indent = "")
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{indent}solid");
        sb.AppendLine($"{indent}{{");
        sb.AppendLine($"{indent}\t\"id\" \"{Id}\"");
        foreach (var side in Sides)
            sb.Append(side.ToVmf(indent + "\t"));
        sb.AppendLine($"{indent}}}");
        return sb.ToString();
    }
}

/// <summary>
/// Represents a side (face) of a brush
/// </summary>
public class BrushSide
{
    private static int _nextId = 1;

    public int Id { get; set; }
    public Vector3 Plane1 { get; set; }
    public Vector3 Plane2 { get; set; }
    public Vector3 Plane3 { get; set; }
    public string Material { get; set; } = "DEV/DEV_MEASUREGENERIC01";
    public string UAxis { get; set; } = "[1 0 0 0] 0.25";
    public string VAxis { get; set; } = "[0 -1 0 0] 0.25";
    public float Rotation { get; set; }
    public int LightmapScale { get; set; } = 16;
    public int SmoothingGroups { get; set; }

    public BrushSide()
    {
        Id = _nextId++;
    }

    public static void ResetIdCounter() => _nextId = 1;

    public string ToVmf(string indent = "")
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{indent}side");
        sb.AppendLine($"{indent}{{");
        sb.AppendLine($"{indent}\t\"id\" \"{Id}\"");
        sb.AppendLine($"{indent}\t\"plane\" \"({Plane1.X} {Plane1.Y} {Plane1.Z}) ({Plane2.X} {Plane2.Y} {Plane2.Z}) ({Plane3.X} {Plane3.Y} {Plane3.Z})\"");
        sb.AppendLine($"{indent}\t\"material\" \"{Material}\"");
        sb.AppendLine($"{indent}\t\"uaxis\" \"{UAxis}\"");
        sb.AppendLine($"{indent}\t\"vaxis\" \"{VAxis}\"");
        sb.AppendLine($"{indent}\t\"rotation\" \"{Rotation}\"");
        sb.AppendLine($"{indent}\t\"lightmapscale\" \"{LightmapScale}\"");
        sb.AppendLine($"{indent}\t\"smoothing_groups\" \"{SmoothingGroups}\"");
        sb.AppendLine($"{indent}}}");
        return sb.ToString();
    }
}
