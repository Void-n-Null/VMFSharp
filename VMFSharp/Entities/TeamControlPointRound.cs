// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Control Point Round (you may have as many of these in the map as you would like).
/// </summary>
public partial class TeamControlPointRound : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "team_control_point_round";

    /// <summary>
    /// LOCALIZED name to print on the RoundInfo panel
    /// </summary>
    public string? CprPrintname { get; set; }

    /// <summary>
    /// The priority value for this round (must be &gt;= 0). Higher priority rounds will be picked first. If multiple rounds have the same priority value, a random selection will be used.
    /// </summary>
    public int CprPriority { get; set; } = 0;

    /// <summary>
    /// Names of the control points included in this round (space delimited). Control points may belong to more than one control point round.  The names of the control points (and the rounds) should all be unique.
    /// </summary>
    public string? CprCpNames { get; set; }

    /// <summary>
    /// Prevent this team from winning by capping all the points
    /// </summary>
    public CprRestrictTeamCapWin CprRestrictTeamCapWin { get; set; } = CprRestrictTeamCapWin.Neither;

    /// <summary>Creates a new TeamControlPointRound</summary>
    public TeamControlPointRound() { }

    /// <summary>Creates a new TeamControlPointRound at the specified position</summary>
    public TeamControlPointRound(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "cpr_printname", CprPrintname);
        WriteProperty(sb, indent, "cpr_priority", CprPriority, 0);
        WriteProperty(sb, indent, "cpr_cp_names", CprCpNames);
        WriteProperty(sb, indent, "cpr_restrict_team_cap_win", CprRestrictTeamCapWin, CprRestrictTeamCapWin.Neither);
    }
}
