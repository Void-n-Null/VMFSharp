// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Arena Entity. This is used to detect an arena map and also to do round specific stuff.
/// </summary>
public partial class TfLogicArena : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_arena";

    /// <summary>
    /// Capture Point Enable Time
    /// </summary>
    public float CapEnableDelay { get; set; } = 0f;

    /// <summary>Creates a new TfLogicArena</summary>
    public TfLogicArena() { }

    /// <summary>Creates a new TfLogicArena at the specified position</summary>
    public TfLogicArena(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "CapEnableDelay", CapEnableDelay, 0f);
    }
}
