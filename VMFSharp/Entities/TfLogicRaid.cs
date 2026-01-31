// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Raid Entity. This is used to detect a Raid map.
/// </summary>
public partial class TfLogicRaid : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_raid";

    /// <summary>Creates a new TfLogicRaid</summary>
    public TfLogicRaid() { }

    /// <summary>Creates a new TfLogicRaid at the specified position</summary>
    public TfLogicRaid(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
