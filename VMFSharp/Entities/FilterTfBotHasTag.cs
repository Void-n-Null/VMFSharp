// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A filter that filters based on the touching bot having specific tags.
/// </summary>
public partial class FilterTfBotHasTag : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "filter_tf_bot_has_tag";

    /// <summary>
    /// Tags required to pass this filter
    /// </summary>
    public string? Tags { get; set; }

    /// <summary>
    /// Does this filter require all specified tags?
    /// </summary>
    public CtfOvertime RequireAllTags { get; set; } = CtfOvertime.Yes;

    /// <summary>Creates a new FilterTfBotHasTag</summary>
    public FilterTfBotHasTag() { }

    /// <summary>Creates a new FilterTfBotHasTag at the specified position</summary>
    public FilterTfBotHasTag(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "tags", Tags);
        WriteProperty(sb, indent, "require_all_tags", RequireAllTags, CtfOvertime.Yes);
    }
}
