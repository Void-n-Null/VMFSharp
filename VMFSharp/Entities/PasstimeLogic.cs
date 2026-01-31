// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Passtime Logic
/// </summary>
public partial class PasstimeLogic : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "passtime_logic";

    /// <summary>
    /// Number of sections
    /// </summary>
    public int NumSections { get; set; } = 0;

    /// <summary>
    /// Ball spawn countdown duration in seconds
    /// </summary>
    public int BallSpawnCountdown { get; set; } = 15;

    /// <summary>
    /// 0 means unlimited.
    /// </summary>
    public float MaxPassRange { get; set; } = 0f;

    /// <summary>Creates a new PasstimeLogic</summary>
    public PasstimeLogic() { }

    /// <summary>Creates a new PasstimeLogic at the specified position</summary>
    public PasstimeLogic(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "num_sections", NumSections, 0);
        WriteProperty(sb, indent, "ball_spawn_countdown", BallSpawnCountdown, 15);
        WriteProperty(sb, indent, "max_pass_range", MaxPassRange, 0f);
    }
}
