// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A Basic Boss
/// </summary>
public partial class BaseBoss : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "base_boss";

    /// <summary>
    /// The Boss' starting health.
    /// </summary>
    public int Health { get; set; } = 1000;

    /// <summary>
    /// The model to be used for this entity.
    /// </summary>
    public string? Model { get; set; } = "models/bots/boss_bot/boss_tank.mdl";

    /// <summary>
    /// Boss' max movement speed
    /// </summary>
    public float Speed { get; set; } = 75f;

    /// <summary>
    /// Start Disabled
    /// </summary>
    public CtfOvertime StartDisabled { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new BaseBoss</summary>
    public BaseBoss() { }

    /// <summary>Creates a new BaseBoss at the specified position</summary>
    public BaseBoss(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new BaseBoss at the specified position with team</summary>
    public BaseBoss(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "health", Health, 1000);
        WriteProperty(sb, indent, "model", Model);
        WriteProperty(sb, indent, "speed", Speed, 75f);
        WriteProperty(sb, indent, "start_disabled", StartDisabled, CtfOvertime.No);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
