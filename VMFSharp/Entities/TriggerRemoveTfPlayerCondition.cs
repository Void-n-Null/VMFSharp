// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A trigger that will remove a condition (or all if set to INVALID) from tf players.
/// </summary>
public partial class TriggerRemoveTfPlayerCondition : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_remove_tf_player_condition";

    /// <summary>
    /// The condition to use.
    /// </summary>
    public TFCondition Condition { get; set; } = TFCondition.TF_COND_INVALID;

    /// <summary>Creates a new TriggerRemoveTfPlayerCondition</summary>
    public TriggerRemoveTfPlayerCondition() { }

    /// <summary>Creates a new TriggerRemoveTfPlayerCondition at the specified position</summary>
    public TriggerRemoveTfPlayerCondition(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "condition", Condition, TFCondition.TF_COND_INVALID);
    }
}
