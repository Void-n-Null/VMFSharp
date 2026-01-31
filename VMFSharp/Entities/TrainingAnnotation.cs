// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Training Annotation
/// </summary>
public partial class TrainingAnnotation : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "training_annotation";

    /// <summary>
    /// The text to be displayed in the annotation popup.
    /// </summary>
    public string? DisplayText { get; set; } = "<Add Text Here>";

    /// <summary>
    /// How long you want the annotation popup to stick around.  If set to 0, it will default to the value in code (1 sec).  If it set to -1, it will last forever.
    /// </summary>
    public float Lifetime { get; set; } = 0f;

    /// <summary>
    /// The vertical offset
    /// </summary>
    public float Offset { get; set; } = 0f;

    /// <summary>Creates a new TrainingAnnotation</summary>
    public TrainingAnnotation() { }

    /// <summary>Creates a new TrainingAnnotation at the specified position</summary>
    public TrainingAnnotation(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "display_text", DisplayText);
        WriteProperty(sb, indent, "lifetime", Lifetime, 0f);
        WriteProperty(sb, indent, "offset", Offset, 0f);
    }
}
