// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Proxy entity for TF Gamerules
/// </summary>
public partial class TfGamerules : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_gamerules";

    /// <summary>
    /// Override the HUD type clients should display.
    /// </summary>
    public HudType HudType { get; set; } = HudType.Default;

    /// <summary>
    /// Allow Overtime for CTF maps.
    /// </summary>
    public CtfOvertime CtfOvertime { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Allow ropes with holiday lights during the holiday event.
    /// </summary>
    public CtfOvertime RopesHolidayLightsAllowed { get; set; } = CtfOvertime.Yes;

    /// <summary>Creates a new TfGamerules</summary>
    public TfGamerules() { }

    /// <summary>Creates a new TfGamerules at the specified position</summary>
    public TfGamerules(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "hud_type", HudType, HudType.Default);
        WriteProperty(sb, indent, "ctf_overtime", CtfOvertime, CtfOvertime.Yes);
        WriteProperty(sb, indent, "ropes_holiday_lights_allowed", RopesHolidayLightsAllowed, CtfOvertime.Yes);
    }
}
