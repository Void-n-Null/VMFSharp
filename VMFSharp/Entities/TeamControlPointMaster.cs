// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Control Point Master
/// </summary>
public partial class TeamControlPointMaster : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "team_control_point_master";

    /// <summary>
    /// Material for the RED Base icon
    /// </summary>
    public string? TeamBaseIcon2 { get; set; } = "sprites/obj_icons/icon_base_red";

    /// <summary>
    /// Material for the BLUE Base icon
    /// </summary>
    public string? TeamBaseIcon3 { get; set; } = "sprites/obj_icons/icon_base_blu";

    /// <summary>
    /// A string that tells the HUD how to lay out the cap points. It should be a string with indexes of cap points seperated by commas to denote a new line. So &lt;2,0 1&gt; would create a pyramid, with cap point 2 on the top and cap points 0 &amp; 1 on the bottom.
    /// </summary>
    public string? Caplayout { get; set; }

    /// <summary>
    /// Set the cap layout custom X position [0,1]
    /// </summary>
    public float CustomPositionX { get; set; } = -1f;

    /// <summary>
    /// Set the cap layout custom Y position [0,1]
    /// </summary>
    public float CustomPositionY { get; set; } = -1f;

    /// <summary>
    /// Prevent this team from winning by capping all the points. This field is ignored if you're using control_point_rounds in your map (set this field inside the rounds).
    /// </summary>
    public CprRestrictTeamCapWin CpmRestrictTeamCapWin { get; set; } = CprRestrictTeamCapWin.Neither;

    /// <summary>
    /// Switch the teams when one team has won the map and the game is going to be reset.
    /// </summary>
    public CtfOvertime SwitchTeams { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Sets the style of scoring used for capture point maps.
    /// </summary>
    public ScoreStyle ScoreStyle { get; set; } = ScoreStyle.AddTeamScoreForEachRoundWon;

    /// <summary>
    /// Determines whether the server may changelevel when mp_timelimit is up before all mini-rounds have been completed (for maps like Dustbowl).
    /// </summary>
    public PlayAllRounds PlayAllRounds { get; set; } = PlayAllRounds.ChangelevelNormally;

    /// <summary>
    /// Rate at which to give partial cap points for area captures.
    /// </summary>
    public float PartialCapPointsRate { get; set; } = 0f;

    /// <summary>Creates a new TeamControlPointMaster</summary>
    public TeamControlPointMaster() { }

    /// <summary>Creates a new TeamControlPointMaster at the specified position</summary>
    public TeamControlPointMaster(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "team_base_icon_2", TeamBaseIcon2);
        WriteProperty(sb, indent, "team_base_icon_3", TeamBaseIcon3);
        WriteProperty(sb, indent, "caplayout", Caplayout);
        WriteProperty(sb, indent, "custom_position_x", CustomPositionX, -1f);
        WriteProperty(sb, indent, "custom_position_y", CustomPositionY, -1f);
        WriteProperty(sb, indent, "cpm_restrict_team_cap_win", CpmRestrictTeamCapWin, CprRestrictTeamCapWin.Neither);
        WriteProperty(sb, indent, "switch_teams", SwitchTeams, CtfOvertime.No);
        WriteProperty(sb, indent, "score_style", ScoreStyle, ScoreStyle.AddTeamScoreForEachRoundWon);
        WriteProperty(sb, indent, "play_all_rounds", PlayAllRounds, PlayAllRounds.ChangelevelNormally);
        WriteProperty(sb, indent, "partial_cap_points_rate", PartialCapPointsRate, 0f);
    }
}
