// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Spell
/// </summary>
public partial class TfSpellPickup : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_spell_pickup";

    /// <summary>
    /// Tier of spells that would be randomly assigned to the player
    /// </summary>
    public Tier Tier { get; set; } = Tier.Common;

    /// <summary>Creates a new TfSpellPickup</summary>
    public TfSpellPickup() { }

    /// <summary>Creates a new TfSpellPickup at the specified position</summary>
    public TfSpellPickup(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "tier", Tier, Tier.Common);
    }
}
