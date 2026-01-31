// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Regeneration zone for players.
/// </summary>
public partial class FuncRegenerate : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_regenerate";

    /// <summary>
    /// The prop_dynamic that represents this zone in the world. The associated model should have appropriate open and close animations for when players interact with the zone.
    /// </summary>
    public string? Associatedmodel { get; set; }

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncRegenerate</summary>
    public FuncRegenerate() { }

    /// <summary>Creates a new FuncRegenerate at the specified position</summary>
    public FuncRegenerate(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncRegenerate at the specified position with team</summary>
    public FuncRegenerate(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "associatedmodel", Associatedmodel);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
