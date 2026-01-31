// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Logic specifically for Mannpower Mode.
/// </summary>
public partial class TfLogicMannpower : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_mannpower";

    /// <summary>Creates a new TfLogicMannpower</summary>
    public TfLogicMannpower() { }

    /// <summary>Creates a new TfLogicMannpower at the specified position</summary>
    public TfLogicMannpower(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
