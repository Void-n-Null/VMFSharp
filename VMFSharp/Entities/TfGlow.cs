// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// tf_glow entity
/// </summary>
public partial class TfGlow : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_glow";

    /// <summary>
    /// Target - ONE TARGET ONLY
    /// </summary>
    public string? Target { get; set; }

    /// <summary>
    /// &lt;r&gt; &lt;g&gt; &lt;b&gt; &lt;a&gt; 0-255
    /// </summary>
    public string? GlowColor { get; set; } = "255 0 0 255";

    /// <summary>
    /// When the glow should be visible
    /// </summary>
    public Mode Mode { get; set; } = Mode.Always;

    /// <summary>Creates a new TfGlow</summary>
    public TfGlow() { }

    /// <summary>Creates a new TfGlow at the specified position</summary>
    public TfGlow(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "target", Target);
        WriteProperty(sb, indent, "GlowColor", GlowColor);
        WriteProperty(sb, indent, "Mode", Mode, Mode.Always);
    }
}
