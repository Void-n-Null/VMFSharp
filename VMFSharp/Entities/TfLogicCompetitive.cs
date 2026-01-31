// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Logic specifically for competitive mode.
/// </summary>
public partial class TfLogicCompetitive : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_competitive";

    /// <summary>Creates a new TfLogicCompetitive</summary>
    public TfLogicCompetitive() { }

    /// <summary>Creates a new TfLogicCompetitive at the specified position</summary>
    public TfLogicCompetitive(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
