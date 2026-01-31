// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A monitor that renders the view from a given point_camera entity.
/// </summary>
public partial class FuncMonitor : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_monitor";

    /// <summary>
    /// Camera name
    /// </summary>
    public string? Target { get; set; }

    /// <summary>Creates a new FuncMonitor</summary>
    public FuncMonitor() { }

    /// <summary>Creates a new FuncMonitor at the specified position</summary>
    public FuncMonitor(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "target", Target);
    }
}
