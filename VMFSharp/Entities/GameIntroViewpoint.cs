// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A viewpoint in the intro camera.
/// </summary>
public partial class GameIntroViewpoint : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "game_intro_viewpoint";

    /// <summary>
    /// Team
    /// </summary>
    public Team_3 TeamNum { get; set; } = Team_3.NoneShared;

    /// <summary>
    /// Step Number. Intro starts at 1.
    /// </summary>
    public int StepNumber { get; set; } = 1;

    /// <summary>
    /// Time to spend here.
    /// </summary>
    public float TimeDelay { get; set; } = 12f;

    /// <summary>
    /// Hint Message here.
    /// </summary>
    public string? HintMessage { get; set; }

    /// <summary>
    /// Game Event To Fire
    /// </summary>
    public string? EventToFire { get; set; }

    /// <summary>
    /// Game Event fire delay
    /// </summary>
    public float EventDelay { get; set; } = 3f;

    /// <summary>
    /// Game Event data
    /// </summary>
    public int EventDataInt { get; set; } = 0;

    /// <summary>
    /// FOV
    /// </summary>
    public float Fov { get; set; } = 0f;

    /// <summary>Creates a new GameIntroViewpoint</summary>
    public GameIntroViewpoint() { }

    /// <summary>Creates a new GameIntroViewpoint at the specified position</summary>
    public GameIntroViewpoint(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new GameIntroViewpoint at the specified position with team</summary>
    public GameIntroViewpoint(Vector3 origin, Team_3 team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team_3.NoneShared);
        WriteProperty(sb, indent, "step_number", StepNumber, 1);
        WriteProperty(sb, indent, "time_delay", TimeDelay, 12f);
        WriteProperty(sb, indent, "hint_message", HintMessage);
        WriteProperty(sb, indent, "event_to_fire", EventToFire);
        WriteProperty(sb, indent, "event_delay", EventDelay, 3f);
        WriteProperty(sb, indent, "event_data_int", EventDataInt, 0);
        WriteProperty(sb, indent, "fov", Fov, 0f);
    }
}
