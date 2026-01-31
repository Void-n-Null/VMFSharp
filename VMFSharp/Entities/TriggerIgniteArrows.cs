// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Trigger that ignites arrows on bows held by Snipers who touch the trigger while looking at the origin.
/// </summary>
public partial class TriggerIgniteArrows : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_ignite_arrows";

    /// <summary>Creates a new TriggerIgniteArrows</summary>
    public TriggerIgniteArrows() { }

    /// <summary>Creates a new TriggerIgniteArrows at the specified position</summary>
    public TriggerIgniteArrows(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
