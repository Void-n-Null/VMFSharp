// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A filter that filters players that are allowed to capture objectives. If the filter mode is Allow, only entities whose team number matches the given team and are not disguised, stealthed or invuln will pass the filter. If the filter mode is Disallow, all entities EXCEPT those players will be allowed.
/// </summary>
public partial class FilterTfPlayerCanCap : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "filter_tf_player_can_cap";

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FilterTfPlayerCanCap</summary>
    public FilterTfPlayerCanCap() { }

    /// <summary>Creates a new FilterTfPlayerCanCap at the specified position</summary>
    public FilterTfPlayerCanCap(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FilterTfPlayerCanCap at the specified position with team</summary>
    public FilterTfPlayerCanCap(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
