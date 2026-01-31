// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A filter that filters damage by a weapon in a certain slot. Used for training purposes
/// </summary>
public partial class FilterTfDamagedByWeaponInSlot : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "filter_tf_damaged_by_weapon_in_slot";

    /// <summary>
    /// Damaged by weapon in slot.
    /// </summary>
    public WeaponSlot WeaponSlot { get; set; } = WeaponSlot.Primary;

    /// <summary>Creates a new FilterTfDamagedByWeaponInSlot</summary>
    public FilterTfDamagedByWeaponInSlot() { }

    /// <summary>Creates a new FilterTfDamagedByWeaponInSlot at the specified position</summary>
    public FilterTfDamagedByWeaponInSlot(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "weaponSlot", WeaponSlot, WeaponSlot.Primary);
    }
}
