// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Halloween 2014 Falling Platform Minigame
/// </summary>
public partial class TfHalloweenMinigameFallingPlatforms : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_halloween_minigame_falling_platforms";

    /// <summary>Creates a new TfHalloweenMinigameFallingPlatforms</summary>
    public TfHalloweenMinigameFallingPlatforms() { }

    /// <summary>Creates a new TfHalloweenMinigameFallingPlatforms at the specified position</summary>
    public TfHalloweenMinigameFallingPlatforms(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
