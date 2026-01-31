// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// Tests a boolean value and fires an output based on whether the value is true or false.  Use this entity to branch between two potential sets of events.
/// </summary>
public partial class LogicBranch : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "logic_branch";

    /// <summary>
    /// Initial value for the boolean value (0 or 1).
    /// </summary>
    public int InitialValue { get; set; } = 0;

    /// <summary>
    /// Name(s) of script files that are executed after all entities have spawned.
    /// </summary>
    public string? Vscripts { get; set; }

    /// <summary>
    /// Name of a function in this entity's script scope which will be called automatically.
    /// </summary>
    public string? Thinkfunction { get; set; }

    /// <summary>Creates a new LogicBranch</summary>
    public LogicBranch() { }

    /// <summary>Creates a new LogicBranch at the specified position</summary>
    public LogicBranch(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "InitialValue", InitialValue);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
    }
}
