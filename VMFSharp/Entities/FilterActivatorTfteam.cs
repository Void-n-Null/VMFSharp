// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A filter that filters by the team of the activator.  The team number to filter by.  If the filter mode is Allow, only entities whose team number matches the given team will  pass the filter. If the filter mode is Disallow, all entities EXCEPT those whose team number  matches the given team will pass the filter.
/// </summary>
public partial class FilterActivatorTfteam : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "filter_activator_tfteam";

    /// <summary>
    /// The team_control_point associated with this filter. The filter does NOT need an associated control point to function properly, but ownership of the control point will control the team number the filter uses (setup during each round start).
    /// </summary>
    public string? Controlpoint { get; set; }

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FilterActivatorTfteam</summary>
    public FilterActivatorTfteam() { }

    /// <summary>Creates a new FilterActivatorTfteam at the specified position</summary>
    public FilterActivatorTfteam(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FilterActivatorTfteam at the specified position with team</summary>
    public FilterActivatorTfteam(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <summary>Creates a new FilterActivatorTfteam with position, team, and control point</summary>
    public FilterActivatorTfteam(Vector3 origin, Team team, string? controlPoint) : base(origin)
    {
        TeamNum = team;
        Controlpoint = controlPoint;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "controlpoint", Controlpoint);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
