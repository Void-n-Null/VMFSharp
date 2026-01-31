// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Bonus Pack
/// </summary>
public partial class ItemBonuspack : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "item_bonuspack";

    /// <summary>
    /// Change the model to something other than the default model.
    /// </summary>
    public string? PowerupModel { get; set; }

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>
    /// Distance at which the prop starts to fade (&lt;0 = use fademaxdist).
    /// </summary>
    public float Fademindist { get; set; } = -1f;

    /// <summary>
    /// Maximum distance at which the prop is visible (0 = don't fade out).
    /// </summary>
    public float Fademaxdist { get; set; } = 0f;

    /// <summary>Creates a new ItemBonuspack</summary>
    public ItemBonuspack() { }

    /// <summary>Creates a new ItemBonuspack at the specified position</summary>
    public ItemBonuspack(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new ItemBonuspack at the specified position with team</summary>
    public ItemBonuspack(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "powerup_model", PowerupModel);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
        WriteProperty(sb, indent, "fademindist", Fademindist, -1f);
        WriteProperty(sb, indent, "fademaxdist", Fademaxdist, 0f);
    }
}
