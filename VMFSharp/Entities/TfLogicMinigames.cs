// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Minigame mode logic.
/// </summary>
public partial class TfLogicMinigames : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_minigames";

    /// <summary>Creates a new TfLogicMinigames</summary>
    public TfLogicMinigames() { }

    /// <summary>Creates a new TfLogicMinigames at the specified position</summary>
    public TfLogicMinigames(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
