// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// ChangeClass zone for players.
/// </summary>
public partial class FuncChangeclass : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_changeclass";

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncChangeclass</summary>
    public FuncChangeclass() { }

    /// <summary>Creates a new FuncChangeclass at the specified position</summary>
    public FuncChangeclass(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncChangeclass at the specified position with team</summary>
    public FuncChangeclass(Vector3 origin, Team team) : base(origin)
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
