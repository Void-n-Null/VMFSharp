// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Halloween Hell Zapper
/// </summary>
public partial class HalloweenZapper : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "halloween_zapper";

    /// <summary>
    /// Custom Touch Trigger
    /// </summary>
    public string? TouchTrigger { get; set; }

    /// <summary>
    /// The particle effect to be played when we fired.
    /// </summary>
    public string? ParticleEffect { get; set; }

    /// <summary>
    /// Type of zapper.
    /// </summary>
    public ZapperType ZapperType { get; set; } = ZapperType.ZapOnTouch;

    /// <summary>Creates a new HalloweenZapper</summary>
    public HalloweenZapper() { }

    /// <summary>Creates a new HalloweenZapper at the specified position</summary>
    public HalloweenZapper(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "touch_trigger", TouchTrigger);
        WriteProperty(sb, indent, "ParticleEffect", ParticleEffect);
        WriteProperty(sb, indent, "ZapperType", ZapperType, ZapperType.ZapOnTouch);
    }
}
