// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Holiday Entity. This is used to detect a holiday map.
/// </summary>
public partial class TfLogicHoliday : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_holiday";

    /// <summary>
    /// Holiday
    /// </summary>
    public HolidayType HolidayType { get; set; } = HolidayType.None;

    /// <summary>
    /// Should players taunt when teleported to Hell.
    /// </summary>
    public CtfOvertime TauntInHell { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Allow Wheel of Doom haunting.
    /// </summary>
    public CtfOvertime AllowHaunting { get; set; } = CtfOvertime.No;

    /// <summary>Creates a new TfLogicHoliday</summary>
    public TfLogicHoliday() { }

    /// <summary>Creates a new TfLogicHoliday at the specified position</summary>
    public TfLogicHoliday(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "holiday_type", HolidayType, HolidayType.None);
        WriteProperty(sb, indent, "tauntInHell", TauntInHell, CtfOvertime.No);
        WriteProperty(sb, indent, "allowHaunting", AllowHaunting, CtfOvertime.No);
    }
}
