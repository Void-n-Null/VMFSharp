// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A brush entity that can block nav areas touching its AABB.
/// </summary>
public partial class FuncNavBlocker : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_nav_blocker";

    /// <summary>
    /// Block the nav for bots on this team
    /// </summary>
    public TeamToBlock TeamToBlock { get; set; } = TeamToBlock.Everyone;

    /// <summary>
    /// Does this func_nav_blocker block flow in the level? Only func_nav_blockers with this enabled will cause flow recomputation on blocking/unblocking.
    /// </summary>
    public CtfOvertime AffectsFlow { get; set; } = CtfOvertime.No;

    /// <summary>Creates a new FuncNavBlocker</summary>
    public FuncNavBlocker() { }

    /// <summary>Creates a new FuncNavBlocker at the specified position</summary>
    public FuncNavBlocker(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "teamToBlock", TeamToBlock, TeamToBlock.Everyone);
        WriteProperty(sb, indent, "affectsFlow", AffectsFlow, CtfOvertime.No);
    }
}
