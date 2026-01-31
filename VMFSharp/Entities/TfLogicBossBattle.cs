// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Boss Battle Entity. This is used to detect a Boss Battle map.
/// </summary>
public partial class TfLogicBossBattle : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_boss_battle";

    /// <summary>Creates a new TfLogicBossBattle</summary>
    public TfLogicBossBattle() { }

    /// <summary>Creates a new TfLogicBossBattle at the specified position</summary>
    public TfLogicBossBattle(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
