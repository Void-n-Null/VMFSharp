// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Entity that tracks the train progress through train escort maps
/// </summary>
public partial class TeamTrainWatcher : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "team_train_watcher";

    /// <summary>
    /// Used to hide the HUD countdown.
    /// </summary>
    public CtfOvertime TrainCanRecede { get; set; } = CtfOvertime.Yes;

    /// <summary>
    /// Length of time before the train begins to recede. 0 = use TF2 default setting of 30 seconds.
    /// </summary>
    public int TrainRecedeTime { get; set; } = 0;

    /// <summary>
    /// Should the train watcher handle all train movement?
    /// </summary>
    public CtfOvertime HandleTrainMovement { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Applies the given modifier to all forward speeds. Only used if the watcher is handling the train movement. [0, 1]
    /// </summary>
    public float SpeedForwardModifier { get; set; } = 1f;

    /// <summary>
    /// Name of the env_spark entities used under the train for backward movement. They should all have the same entity name. Only used if the watcher is handling the train movement.
    /// </summary>
    public string? EnvSparkName { get; set; }

    /// <summary>
    /// Train to watch.
    /// </summary>
    public string? Train { get; set; }

    /// <summary>
    /// Node that the path starts at.
    /// </summary>
    public string? StartNode { get; set; }

    /// <summary>
    /// Node that the path ends at.
    /// </summary>
    public string? GoalNode { get; set; }

    /// <summary>
    /// Linked PathTrack 1
    /// </summary>
    public string? LinkedPathtrack1 { get; set; }

    /// <summary>
    /// Linked CP 1
    /// </summary>
    public string? LinkedCp1 { get; set; }

    /// <summary>
    /// Linked PathTrack 2
    /// </summary>
    public string? LinkedPathtrack2 { get; set; }

    /// <summary>
    /// Linked CP 2
    /// </summary>
    public string? LinkedCp2 { get; set; }

    /// <summary>
    /// Linked PathTrack 3
    /// </summary>
    public string? LinkedPathtrack3 { get; set; }

    /// <summary>
    /// Linked CP 3
    /// </summary>
    public string? LinkedCp3 { get; set; }

    /// <summary>
    /// Linked PathTrack 4
    /// </summary>
    public string? LinkedPathtrack4 { get; set; }

    /// <summary>
    /// Linked CP 4
    /// </summary>
    public string? LinkedCp4 { get; set; }

    /// <summary>
    /// Linked PathTrack 5
    /// </summary>
    public string? LinkedPathtrack5 { get; set; }

    /// <summary>
    /// Linked CP 5
    /// </summary>
    public string? LinkedCp5 { get; set; }

    /// <summary>
    /// Linked PathTrack 6
    /// </summary>
    public string? LinkedPathtrack6 { get; set; }

    /// <summary>
    /// Linked CP 6
    /// </summary>
    public string? LinkedCp6 { get; set; }

    /// <summary>
    /// Linked PathTrack 7
    /// </summary>
    public string? LinkedPathtrack7 { get; set; }

    /// <summary>
    /// Linked CP 7
    /// </summary>
    public string? LinkedCp7 { get; set; }

    /// <summary>
    /// Linked PathTrack 8
    /// </summary>
    public string? LinkedPathtrack8 { get; set; }

    /// <summary>
    /// Linked CP 8
    /// </summary>
    public string? LinkedCp8 { get; set; }

    /// <summary>
    /// Min Speed for Speed Level 1
    /// </summary>
    public float HudMinSpeedLevel1 { get; set; } = 30f;

    /// <summary>
    /// Min Speed for Speed Level 2
    /// </summary>
    public float HudMinSpeedLevel2 { get; set; } = 60f;

    /// <summary>
    /// Min Speed for Speed Level 3
    /// </summary>
    public float HudMinSpeedLevel3 { get; set; } = 90f;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Creates a new TeamTrainWatcher</summary>
    public TeamTrainWatcher() { }

    /// <summary>Creates a new TeamTrainWatcher at the specified position</summary>
    public TeamTrainWatcher(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new TeamTrainWatcher at the specified position with team</summary>
    public TeamTrainWatcher(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "train_can_recede", TrainCanRecede, CtfOvertime.Yes);
        WriteProperty(sb, indent, "train_recede_time", TrainRecedeTime, 0);
        WriteProperty(sb, indent, "handle_train_movement", HandleTrainMovement, CtfOvertime.No);
        WriteProperty(sb, indent, "speed_forward_modifier", SpeedForwardModifier, 1f);
        WriteProperty(sb, indent, "env_spark_name", EnvSparkName);
        WriteProperty(sb, indent, "train", Train);
        WriteProperty(sb, indent, "start_node", StartNode);
        WriteProperty(sb, indent, "goal_node", GoalNode);
        WriteProperty(sb, indent, "linked_pathtrack_1", LinkedPathtrack1);
        WriteProperty(sb, indent, "linked_cp_1", LinkedCp1);
        WriteProperty(sb, indent, "linked_pathtrack_2", LinkedPathtrack2);
        WriteProperty(sb, indent, "linked_cp_2", LinkedCp2);
        WriteProperty(sb, indent, "linked_pathtrack_3", LinkedPathtrack3);
        WriteProperty(sb, indent, "linked_cp_3", LinkedCp3);
        WriteProperty(sb, indent, "linked_pathtrack_4", LinkedPathtrack4);
        WriteProperty(sb, indent, "linked_cp_4", LinkedCp4);
        WriteProperty(sb, indent, "linked_pathtrack_5", LinkedPathtrack5);
        WriteProperty(sb, indent, "linked_cp_5", LinkedCp5);
        WriteProperty(sb, indent, "linked_pathtrack_6", LinkedPathtrack6);
        WriteProperty(sb, indent, "linked_cp_6", LinkedCp6);
        WriteProperty(sb, indent, "linked_pathtrack_7", LinkedPathtrack7);
        WriteProperty(sb, indent, "linked_cp_7", LinkedCp7);
        WriteProperty(sb, indent, "linked_pathtrack_8", LinkedPathtrack8);
        WriteProperty(sb, indent, "linked_cp_8", LinkedCp8);
        WriteProperty(sb, indent, "hud_min_speed_level_1", HudMinSpeedLevel1, 30f);
        WriteProperty(sb, indent, "hud_min_speed_level_2", HudMinSpeedLevel2, 60f);
        WriteProperty(sb, indent, "hud_min_speed_level_3", HudMinSpeedLevel3, 90f);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
    }
}
