// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Crocs live here!
/// </summary>
public partial class FuncCroc : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_croc";

    /// <summary>
    /// Optional filter to use to see if activator triggers me.
    /// </summary>
    public string? Filtername { get; set; }

    /// <summary>
    /// The model to be used for this entity.
    /// </summary>
    public string? CrocModel { get; set; } = "models/props_island/crocodile/crocodile.mdl";

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncCroc</summary>
    public FuncCroc() { }

    /// <summary>Creates a new FuncCroc at the specified position</summary>
    public FuncCroc(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncCroc at the specified position with team</summary>
    public FuncCroc(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "filtername", Filtername);
        WriteProperty(sb, indent, "croc_model", CrocModel);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
