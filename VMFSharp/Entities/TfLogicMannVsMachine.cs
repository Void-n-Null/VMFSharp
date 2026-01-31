// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Mann VS Machine Entity. This is used to detect a Mann VS Machine map.
/// </summary>
public partial class TfLogicMannVsMachine : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_mann_vs_machine";

    /// <summary>Creates a new TfLogicMannVsMachine</summary>
    public TfLogicMannVsMachine() { }

    /// <summary>Creates a new TfLogicMannVsMachine at the specified position</summary>
    public TfLogicMannVsMachine(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
