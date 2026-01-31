// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// An entity that displays text on player's screens, in pretty tf hud format
/// </summary>
public partial class GameTextTf : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "game_text_tf";

    /// <summary>
    /// Message to display onscreen.
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Hud icon ( from mod_textures.res ) to display.
    /// </summary>
    public string? Icon { get; set; }

    /// <summary>
    /// Audience
    /// </summary>
    public DisplayToTeam DisplayToTeam { get; set; } = DisplayToTeam.Everyone;

    /// <summary>
    /// Background Panel Color
    /// </summary>
    public Background Background { get; set; } = Background.Grey;

    /// <summary>Creates a new GameTextTf</summary>
    public GameTextTf() { }

    /// <summary>Creates a new GameTextTf at the specified position</summary>
    public GameTextTf(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "message", Message);
        WriteProperty(sb, indent, "icon", Icon);
        WriteProperty(sb, indent, "display_to_team", DisplayToTeam, DisplayToTeam.Everyone);
        WriteProperty(sb, indent, "background", Background, Background.Grey);
    }
}
