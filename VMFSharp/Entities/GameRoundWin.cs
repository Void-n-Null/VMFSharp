// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Tells the game rules that the round has either been won (if a team is assigned)  or enter Sudden Death mode (if no team is assigned).
/// </summary>
public partial class GameRoundWin : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "game_round_win";

    /// <summary>
    /// Team
    /// </summary>
    public Team_1 TeamNum { get; set; } = Team_1.NoneSuddenDeath;

    /// <summary>
    /// Force the map to reset during the force respawn after the round is over.
    /// </summary>
    public CtfOvertime ForceMapReset { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Switch the teams when the game is going to be reset.
    /// </summary>
    public CtfOvertime SwitchTeams { get; set; } = CtfOvertime.No;

    /// <summary>Creates a new GameRoundWin</summary>
    public GameRoundWin() { }

    /// <summary>Creates a new GameRoundWin at the specified position</summary>
    public GameRoundWin(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new GameRoundWin at the specified position with team</summary>
    public GameRoundWin(Vector3 origin, Team_1 team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team_1.NoneSuddenDeath);
        WriteProperty(sb, indent, "force_map_reset", ForceMapReset, CtfOvertime.Yes);
        WriteProperty(sb, indent, "switch_teams", SwitchTeams, CtfOvertime.No);
    }
}
