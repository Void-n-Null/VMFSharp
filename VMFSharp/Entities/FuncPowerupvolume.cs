// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Players touching this volume will get a temporary, powerful upgrade.
/// </summary>
public partial class FuncPowerupvolume : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_powerupvolume";

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new FuncPowerupvolume</summary>
    public FuncPowerupvolume() { }

    /// <summary>Creates a new FuncPowerupvolume at the specified position</summary>
    public FuncPowerupvolume(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncPowerupvolume at the specified position with team</summary>
    public FuncPowerupvolume(Vector3 origin, Team team) : base(origin)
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
