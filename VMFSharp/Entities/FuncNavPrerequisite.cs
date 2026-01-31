// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A trigger volume that requires bots to do perform a task before they can move through it.
/// </summary>
public partial class FuncNavPrerequisite : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_nav_prerequisite";

    /// <summary>
    /// What must be done to move through this volume
    /// </summary>
    public Task Task { get; set; } = Task.DestroyEntityValueMaxRangeToAttackFrom1ForNoRangeRestriction;

    /// <summary>
    /// The subject entity of the Task
    /// </summary>
    public string? Entity { get; set; }

    /// <summary>
    /// A Task-specific value
    /// </summary>
    public float Value { get; set; } = 0f;

    /// <summary>
    /// Start Disabled
    /// </summary>
    public CtfOvertime StartDisabled { get; set; } = CtfOvertime.No;

    /// <summary>Creates a new FuncNavPrerequisite</summary>
    public FuncNavPrerequisite() { }

    /// <summary>Creates a new FuncNavPrerequisite at the specified position</summary>
    public FuncNavPrerequisite(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "Task", Task, Task.DestroyEntityValueMaxRangeToAttackFrom1ForNoRangeRestriction);
        WriteProperty(sb, indent, "Entity", Entity);
        WriteProperty(sb, indent, "Value", Value, 0f);
        WriteProperty(sb, indent, "start_disabled", StartDisabled, CtfOvertime.No);
    }
}
