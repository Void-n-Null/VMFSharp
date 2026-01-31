// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Observer Point
/// </summary>
public partial class InfoObserverPoint : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "info_observer_point";

    /// <summary>
    /// An entity associated with this point that can be owned by a team (such as a flag or control point). Players will only be able to use this observer point if their team owns the associated team entity.
    /// </summary>
    public string? AssociatedTeamEntity { get; set; }

    /// <summary>
    /// This marks this point as a welcome point. Players use this when connectig to servers the first time.
    /// </summary>
    public CtfOvertime Defaultwelcome { get; set; } = CtfOvertime.No;

    /// <summary>
    /// FOV
    /// </summary>
    public float Fov { get; set; } = 0f;

    /// <summary>
    /// Marks this point as a camera for the match summary.
    /// </summary>
    public CtfOvertime MatchSummary { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new InfoObserverPoint</summary>
    public InfoObserverPoint() { }

    /// <summary>Creates a new InfoObserverPoint at the specified position</summary>
    public InfoObserverPoint(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new InfoObserverPoint at the specified position with team</summary>
    public InfoObserverPoint(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "associated_team_entity", AssociatedTeamEntity);
        WriteProperty(sb, indent, "defaultwelcome", Defaultwelcome, CtfOvertime.No);
        WriteProperty(sb, indent, "fov", Fov, 0f);
        WriteProperty(sb, indent, "match_summary", MatchSummary, CtfOvertime.No);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
