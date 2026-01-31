// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Halloween pickup
/// </summary>
public partial class TfHalloweenPickup : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_halloween_pickup";

    /// <summary>
    /// The sound script entry that is played when the item is picked up.
    /// </summary>
    public string? PickupSound { get; set; }

    /// <summary>
    /// The particle effect that is displayed when the item is picked up.
    /// </summary>
    public string? PickupParticle { get; set; }

    /// <summary>Creates a new TfHalloweenPickup</summary>
    public TfHalloweenPickup() { }

    /// <summary>Creates a new TfHalloweenPickup at the specified position</summary>
    public TfHalloweenPickup(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "pickup_sound", PickupSound);
        WriteProperty(sb, indent, "pickup_particle", PickupParticle);
    }
}
