// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Tank Boss
/// </summary>
public partial class TankBoss : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tank_boss";

    /// <summary>Creates a new TankBoss</summary>
    public TankBoss() { }

    /// <summary>Creates a new TankBoss at the specified position</summary>
    public TankBoss(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
