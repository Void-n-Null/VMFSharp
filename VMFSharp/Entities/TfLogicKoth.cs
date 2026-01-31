// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// King of the Hill Entity. This is used to detect a KOTH map.
/// </summary>
public partial class TfLogicKoth : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_koth";

    /// <summary>
    /// Initial timer length for each team.
    /// </summary>
    public int TimerLength { get; set; } = 180;

    /// <summary>
    /// Time to wait before unlocking the point in CP KOTH maps.
    /// </summary>
    public int UnlockPoint { get; set; } = 30;

    /// <summary>Creates a new TfLogicKoth</summary>
    public TfLogicKoth() { }

    /// <summary>Creates a new TfLogicKoth at the specified position</summary>
    public TfLogicKoth(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "timer_length", TimerLength, 180);
        WriteProperty(sb, indent, "unlock_point", UnlockPoint, 30);
    }
}
