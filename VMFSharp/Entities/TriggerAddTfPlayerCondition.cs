// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A trigger that will add a condition to tf players.
/// </summary>
public partial class TriggerAddTfPlayerCondition : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_add_tf_player_condition";

    /// <summary>
    /// The duration of the condition. NOTE: -1 duration means last until the player exits the trigger.
    /// </summary>
    public float Duration { get; set; } = 0f;

    /// <summary>
    /// The condition to use.
    /// </summary>
    public TFCondition Condition { get; set; } = TFCondition.TF_COND_INVALID;

    /// <summary>Creates a new TriggerAddTfPlayerCondition</summary>
    public TriggerAddTfPlayerCondition() { }

    /// <summary>Creates a new TriggerAddTfPlayerCondition at the specified position</summary>
    public TriggerAddTfPlayerCondition(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "duration", Duration, 0f);
        WriteProperty(sb, indent, "condition", Condition, TFCondition.TF_COND_INVALID);
    }
}
