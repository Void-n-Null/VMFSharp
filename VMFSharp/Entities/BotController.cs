// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// An entity used to create a bot, and then issue commands to it.
/// </summary>
public partial class BotController : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "bot_controller";

    /// <summary>
    /// Team
    /// </summary>
    public Team_4 TeamNum { get; set; } = Team_4.Red;

    /// <summary>
    /// The class the bot will spawn as.
    /// </summary>
    public TFClass_5 BotClass { get; set; } = TFClass_5.Random;

    /// <summary>
    /// Name of the bot.
    /// </summary>
    public string? BotName { get; set; }

    /// <summary>Creates a new BotController</summary>
    public BotController() { }

    /// <summary>Creates a new BotController at the specified position</summary>
    public BotController(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new BotController at the specified position with team</summary>
    public BotController(Vector3 origin, Team_4 team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team_4.Red);
        WriteProperty(sb, indent, "bot_class", BotClass, TFClass_5.Random);
        WriteProperty(sb, indent, "bot_name", BotName);
    }
}
