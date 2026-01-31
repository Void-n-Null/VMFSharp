// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A filter that filters by conditions on a player
/// </summary>
public partial class FilterTfCondition : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "filter_tf_condition";

    /// <summary>
    /// The condition to use.
    /// </summary>
    public TFCondition Condition { get; set; } = TFCondition.TF_COND_INVALID;

    /// <summary>Creates a new FilterTfCondition</summary>
    public FilterTfCondition() { }

    /// <summary>Creates a new FilterTfCondition at the specified position</summary>
    public FilterTfCondition(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "condition", Condition, TFCondition.TF_COND_INVALID);
    }
}
