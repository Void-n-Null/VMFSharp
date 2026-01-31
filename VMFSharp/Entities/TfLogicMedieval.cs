// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Medieval Mode Entity. This is used to detect a Medieval map.
/// </summary>
public partial class TfLogicMedieval : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_medieval";

    /// <summary>Creates a new TfLogicMedieval</summary>
    public TfLogicMedieval() { }

    /// <summary>Creates a new TfLogicMedieval at the specified position</summary>
    public TfLogicMedieval(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
