// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Engineer no-build area.
/// </summary>
public partial class FuncNobuild : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_nobuild";

    /// <summary>
    /// Sentries are allowed to be built in this volume
    /// </summary>
    public CtfOvertime AllowSentry { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Dispensers are allowed to be built in this volume
    /// </summary>
    public CtfOvertime AllowDispenser { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Teleporters are allowed to be built in this volume
    /// </summary>
    public CtfOvertime AllowTeleporters { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Destroy buildings when activated
    /// </summary>
    public CtfOvertime DestroyBuildings { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncNobuild</summary>
    public FuncNobuild() { }

    /// <summary>Creates a new FuncNobuild at the specified position</summary>
    public FuncNobuild(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncNobuild at the specified position with team</summary>
    public FuncNobuild(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "AllowSentry", AllowSentry, CtfOvertime.No);
        WriteProperty(sb, indent, "AllowDispenser", AllowDispenser, CtfOvertime.No);
        WriteProperty(sb, indent, "AllowTeleporters", AllowTeleporters, CtfOvertime.No);
        WriteProperty(sb, indent, "DestroyBuildings", DestroyBuildings, CtfOvertime.No);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
