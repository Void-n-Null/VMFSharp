// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Define 'hint' regions for TFBot behaviors
/// </summary>
public partial class FuncTfbotHint : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_tfbot_hint";

    /// <summary>
    /// Which team will use this hint
    /// </summary>
    public Team_2 Team { get; set; } = Team_2.Everyone;

    /// <summary>
    /// What is the hint
    /// </summary>
    public Hint Hint { get; set; } = Hint.SniperSpotAimAtHintOrigin;

    /// <summary>Creates a new FuncTfbotHint</summary>
    public FuncTfbotHint() { }

    /// <summary>Creates a new FuncTfbotHint at the specified position</summary>
    public FuncTfbotHint(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncTfbotHint at the specified position with team</summary>
    public FuncTfbotHint(Vector3 origin, Team_2 team) : base(origin)
    {
        Team = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "team", Team, Team_2.Everyone);
        WriteProperty(sb, indent, "hint", Hint, Hint.SniperSpotAimAtHintOrigin);
    }
}
