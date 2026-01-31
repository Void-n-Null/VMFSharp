// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Pumpkin Bomb
/// </summary>
public partial class TfPumpkinBomb : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_pumpkin_bomb";

    /// <summary>Creates a new TfPumpkinBomb</summary>
    public TfPumpkinBomb() { }

    /// <summary>Creates a new TfPumpkinBomb at the specified position</summary>
    public TfPumpkinBomb(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
