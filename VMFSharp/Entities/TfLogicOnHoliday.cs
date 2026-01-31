// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// This entity allows you execute map actions on holidays. Will send all relevant outputs every time the Fire input is called.
/// </summary>
public partial class TfLogicOnHoliday : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_on_holiday";

    /// <summary>Creates a new TfLogicOnHoliday</summary>
    public TfLogicOnHoliday() { }

    /// <summary>Creates a new TfLogicOnHoliday at the specified position</summary>
    public TfLogicOnHoliday(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
