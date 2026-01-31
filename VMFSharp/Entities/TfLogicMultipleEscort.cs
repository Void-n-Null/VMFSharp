// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Multiple Escort Entity. This is used to detect a payload map with trains for both teams.
/// </summary>
public partial class TfLogicMultipleEscort : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_multiple_escort";

    /// <summary>Creates a new TfLogicMultipleEscort</summary>
    public TfLogicMultipleEscort() { }

    /// <summary>Creates a new TfLogicMultipleEscort at the specified position</summary>
    public TfLogicMultipleEscort(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
