// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Team Fortress flag entity.
/// </summary>
public partial class ItemTeamflag : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "item_teamflag";

    /// <summary>
    /// Length of time (in seconds) before dropped flag/intelligence returns to base.
    /// </summary>
    public int ReturnTime { get; set; } = 60;

    /// <summary>
    /// Only used for the Invade game type. When should a dropped Invade flag become neutral?
    /// </summary>
    public NeutralType NeutralType { get; set; } = NeutralType.Default30Seconds;

    /// <summary>
    /// Only used for the Invade game type. When the Invade flag is captured, how should the team be rewarded? 'Score' is the team score in the scoreboard. 'Capture count' is the team capture count used in the HUD.
    /// </summary>
    public ScoringType ScoringType { get; set; } = ScoringType.IncrementScore;

    /// <summary>
    /// The model to be used for this entity.
    /// </summary>
    public string? FlagModel { get; set; } = "models/flag/briefcase.mdl";

    /// <summary>
    /// The icons used for the HUD in some game modes. Format: materials/vgui/[materialname]_red and materials/vgui/[materialname]_blue
    /// </summary>
    public string? FlagIcon { get; set; } = "../hud/objectives_flagpanel_carried";

    /// <summary>
    /// Particle effect used for the falling paper trail.
    /// </summary>
    public string? FlagPaper { get; set; } = "player_intel_papertrail";

    /// <summary>
    /// Materials used for the trail effect. Format: materials/effects/[materialname]_red and materials/effects/[materialname]_blu
    /// </summary>
    public string? FlagTrail { get; set; } = "flagtrail";

    /// <summary>
    /// Use trail effect when the player is carrying the flag.
    /// </summary>
    public TrailEffect TrailEffect { get; set; } = TrailEffect.AllEffects;

    /// <summary>
    /// Flag appears semitransparent when disabled.
    /// </summary>
    public CtfOvertime VisibleWhenDisabled { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Flag uses shot-clock mode, which means that the timer doesn't reset to the full time when an attacking player touches it.
    /// </summary>
    public CtfOvertime ShotClockMode { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Player Destruction or Robot Destruction mode: Point value of this flag pickup.
    /// </summary>
    public int PointValue { get; set; } = 0;

    /// <summary>
    /// Used only for MvM mode. Determines if the flag should return home between waves.
    /// </summary>
    public CtfOvertime ReturnBetweenWaves { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Tags used for the AI bomb carrier to avoid nav areas that have matching tags. Tags need to be separated by empty space.
    /// </summary>
    public string? Tags { get; set; }

    /// <summary>
    /// Type of game this flag will be used for.
    /// </summary>
    public GameType GameType { get; set; } = GameType.CTF;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new ItemTeamflag</summary>
    public ItemTeamflag() { }

    /// <summary>Creates a new ItemTeamflag at the specified position</summary>
    public ItemTeamflag(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new ItemTeamflag at the specified position with team</summary>
    public ItemTeamflag(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "ReturnTime", ReturnTime, 60);
        WriteProperty(sb, indent, "NeutralType", NeutralType, NeutralType.Default30Seconds);
        WriteProperty(sb, indent, "ScoringType", ScoringType, ScoringType.IncrementScore);
        WriteProperty(sb, indent, "flag_model", FlagModel);
        WriteProperty(sb, indent, "flag_icon", FlagIcon);
        WriteProperty(sb, indent, "flag_paper", FlagPaper);
        WriteProperty(sb, indent, "flag_trail", FlagTrail);
        WriteProperty(sb, indent, "trail_effect", TrailEffect, TrailEffect.AllEffects);
        WriteProperty(sb, indent, "VisibleWhenDisabled", VisibleWhenDisabled, CtfOvertime.No);
        WriteProperty(sb, indent, "ShotClockMode", ShotClockMode, CtfOvertime.No);
        WriteProperty(sb, indent, "PointValue", PointValue, 0);
        WriteProperty(sb, indent, "ReturnBetweenWaves", ReturnBetweenWaves, CtfOvertime.Yes);
        WriteProperty(sb, indent, "tags", Tags);
        WriteProperty(sb, indent, "GameType", GameType, GameType.CTF);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
