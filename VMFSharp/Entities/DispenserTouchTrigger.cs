// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Trigger for dispenser healing bounds
/// </summary>
public partial class DispenserTouchTrigger : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "dispenser_touch_trigger";

    /// <summary>Creates a new DispenserTouchTrigger</summary>
    public DispenserTouchTrigger() { }

    /// <summary>Creates a new DispenserTouchTrigger at the specified position</summary>
    public DispenserTouchTrigger(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
