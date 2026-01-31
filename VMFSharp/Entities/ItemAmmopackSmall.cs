// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Ammo Pack Small
/// </summary>
public partial class ItemAmmopackSmall : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "item_ammopack_small";

    /// <summary>Creates a new ItemAmmopackSmall</summary>
    public ItemAmmopackSmall() { }

    /// <summary>Creates a new ItemAmmopackSmall at the specified position</summary>
    public ItemAmmopackSmall(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
