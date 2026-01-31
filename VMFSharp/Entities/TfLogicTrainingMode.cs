// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Training logic entity. This is used to detect a training map.
/// </summary>
public partial class TfLogicTrainingMode : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_training_mode";

    /// <summary>
    /// Next map to load when the current one is finished.
    /// </summary>
    public NextMap NextMap { get; set; } = NextMap.Tr_Dustbowl;

    /// <summary>Creates a new TfLogicTrainingMode</summary>
    public TfLogicTrainingMode() { }

    /// <summary>Creates a new TfLogicTrainingMode at the specified position</summary>
    public TfLogicTrainingMode(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "nextMap", NextMap);
    }
}
