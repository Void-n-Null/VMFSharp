// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Ammo Pack Full
/// </summary>
public partial class ItemAmmopackFull : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "item_ammopack_full";

    /// <summary>Creates a new ItemAmmopackFull</summary>
    public ItemAmmopackFull() { }

    /// <summary>Creates a new ItemAmmopackFull at the specified position</summary>
    public ItemAmmopackFull(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
