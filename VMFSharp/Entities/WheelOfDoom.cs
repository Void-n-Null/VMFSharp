// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Wheel of Doom
/// </summary>
public partial class WheelOfDoom : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "wheel_of_doom";

    /// <summary>
    /// How long effects should last before they are automatically removed.
    /// </summary>
    public float EffectDuration { get; set; } = 30f;

    /// <summary>
    /// Has Spiral
    /// </summary>
    public CtfOvertime HasSpiral { get; set; } = CtfOvertime.No;

    /// <summary>Creates a new WheelOfDoom</summary>
    public WheelOfDoom() { }

    /// <summary>Creates a new WheelOfDoom at the specified position</summary>
    public WheelOfDoom(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "effect_duration", EffectDuration, 30f);
        WriteProperty(sb, indent, "has_spiral", HasSpiral, CtfOvertime.No);
    }
}
