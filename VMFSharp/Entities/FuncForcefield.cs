// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Brushes that become visible to enemy players when they get close. Use them to mark areas that they're unable to enter.
/// </summary>
public partial class FuncForcefield : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_forcefield";

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncForcefield</summary>
    public FuncForcefield() { }

    /// <summary>Creates a new FuncForcefield at the specified position</summary>
    public FuncForcefield(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncForcefield at the specified position with team</summary>
    public FuncForcefield(Vector3 origin, Team team) : base(origin)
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
