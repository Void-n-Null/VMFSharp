// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Grenades protected area.
/// </summary>
public partial class FuncNogrenades : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_nogrenades";

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncNogrenades</summary>
    public FuncNogrenades() { }

    /// <summary>Creates a new FuncNogrenades at the specified position</summary>
    public FuncNogrenades(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncNogrenades at the specified position with team</summary>
    public FuncNogrenades(Vector3 origin, Team team) : base(origin)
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
