// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Halloween 2014 Minigame
/// </summary>
public partial class TfHalloweenMinigame : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_halloween_minigame";

    /// <summary>
    /// Which minigame is this
    /// </summary>
    public MinigameType MinigameType { get; set; } = MinigameType.HalloweenCollection;

    /// <summary>Creates a new TfHalloweenMinigame</summary>
    public TfHalloweenMinigame() { }

    /// <summary>Creates a new TfHalloweenMinigame at the specified position</summary>
    public TfHalloweenMinigame(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "MinigameType", MinigameType, MinigameType.HalloweenCollection);
    }
}
