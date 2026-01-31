// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Entity specifies what classes TFBots can choose
/// </summary>
public partial class BotRoster : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "bot_roster";

    /// <summary>
    /// Team
    /// </summary>
    public Team_6 Team { get; set; } = Team_6.Any;

    /// <summary>
    /// Allow TFBots to choose a new class when they respawn.
    /// </summary>
    public CtfOvertime AllowClassChanges { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Allow TFBots to choose Scouts as a class.
    /// </summary>
    public CtfOvertime AllowScout { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Allow TFBots to choose Snipers as a class.
    /// </summary>
    public CtfOvertime AllowSniper { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Allow TFBots to choose Soldiers as a class.
    /// </summary>
    public CtfOvertime AllowSoldier { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Allow TFBots to choose Demoman as a class.
    /// </summary>
    public CtfOvertime AllowDemoman { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Allow TFBots to choose Medics as a class.
    /// </summary>
    public CtfOvertime AllowMedic { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Allow TFBots to choose Heavy as a class.
    /// </summary>
    public CtfOvertime AllowHeavy { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Allow TFBots to choose Pyro as a class.
    /// </summary>
    public CtfOvertime AllowPyro { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Allow TFBots to choose Spy as a class.
    /// </summary>
    public CtfOvertime AllowSpy { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Allow TFBots to choose Engineer as a class.
    /// </summary>
    public CtfOvertime AllowEngineer { get; set; } = CtfOvertime.Yes;

    /// <summary>Creates a new BotRoster</summary>
    public BotRoster() { }

    /// <summary>Creates a new BotRoster at the specified position</summary>
    public BotRoster(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new BotRoster at the specified position with team</summary>
    public BotRoster(Vector3 origin, Team_6 team) : base(origin)
    {
        Team = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "team", Team, Team_6.Any);
        WriteProperty(sb, indent, "allowClassChanges", AllowClassChanges, CtfOvertime.Yes);
        WriteProperty(sb, indent, "allowScout", AllowScout, CtfOvertime.Yes);
        WriteProperty(sb, indent, "allowSniper", AllowSniper, CtfOvertime.Yes);
        WriteProperty(sb, indent, "allowSoldier", AllowSoldier, CtfOvertime.Yes);
        WriteProperty(sb, indent, "allowDemoman", AllowDemoman, CtfOvertime.Yes);
        WriteProperty(sb, indent, "allowMedic", AllowMedic, CtfOvertime.Yes);
        WriteProperty(sb, indent, "allowHeavy", AllowHeavy, CtfOvertime.Yes);
        WriteProperty(sb, indent, "allowPyro", AllowPyro, CtfOvertime.Yes);
        WriteProperty(sb, indent, "allowSpy", AllowSpy, CtfOvertime.Yes);
        WriteProperty(sb, indent, "allowEngineer", AllowEngineer, CtfOvertime.Yes);
    }
}
