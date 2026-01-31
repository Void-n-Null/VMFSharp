// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Halloween Fortune Teller trigger
/// </summary>
public partial class HalloweenFortuneTeller : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "halloween_fortune_teller";

    /// <summary>
    /// Where to teleport the red team
    /// </summary>
    public string? RedTeleport { get; set; }

    /// <summary>
    /// Where to teleport the blue team
    /// </summary>
    public string? BlueTeleport { get; set; }

    /// <summary>Creates a new HalloweenFortuneTeller</summary>
    public HalloweenFortuneTeller() { }

    /// <summary>Creates a new HalloweenFortuneTeller at the specified position</summary>
    public HalloweenFortuneTeller(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "red_teleport", RedTeleport);
        WriteProperty(sb, indent, "blue_teleport", BlueTeleport);
    }
}
