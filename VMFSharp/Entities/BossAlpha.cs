// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// The Giant Robot Boss
/// </summary>
public partial class BossAlpha : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "boss_alpha";

    /// <summary>Creates a new BossAlpha</summary>
    public BossAlpha() { }

    /// <summary>Creates a new BossAlpha at the specified position</summary>
    public BossAlpha(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
