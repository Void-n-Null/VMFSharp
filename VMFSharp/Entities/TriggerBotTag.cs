// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A trigger that will open/close the door base filtered objects.
/// </summary>
public partial class TriggerBotTag : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_bot_tag";

    /// <summary>
    /// Add/Remove these tags.
    /// </summary>
    public string? Tags { get; set; }

    /// <summary>
    /// Add/Remove tags operation.
    /// </summary>
    public Add Add { get; set; } = Add.AddTag;

    /// <summary>Creates a new TriggerBotTag</summary>
    public TriggerBotTag() { }

    /// <summary>Creates a new TriggerBotTag at the specified position</summary>
    public TriggerBotTag(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "tags", Tags);
        WriteProperty(sb, indent, "add", Add, Add.AddTag);
    }
}
