// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A trigger used to mark where players can steal credits.
/// </summary>
public partial class TriggerRdVaultTrigger : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_rd_vault_trigger";

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new TriggerRdVaultTrigger</summary>
    public TriggerRdVaultTrigger() { }

    /// <summary>Creates a new TriggerRdVaultTrigger at the specified position</summary>
    public TriggerRdVaultTrigger(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new TriggerRdVaultTrigger at the specified position with team</summary>
    public TriggerRdVaultTrigger(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
