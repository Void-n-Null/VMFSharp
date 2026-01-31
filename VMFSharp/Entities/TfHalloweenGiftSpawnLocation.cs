// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Halloween Gift Spawn Locations - Location saved by GameRules. Deleted after map load
/// </summary>
public partial class TfHalloweenGiftSpawnLocation : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_halloween_gift_spawn_location";

    /// <summary>Creates a new TfHalloweenGiftSpawnLocation</summary>
    public TfHalloweenGiftSpawnLocation() { }

    /// <summary>Creates a new TfHalloweenGiftSpawnLocation at the specified position</summary>
    public TfHalloweenGiftSpawnLocation(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
