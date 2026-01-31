// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Player Destruction Entity. This is used to detect a Player Destruction map.
/// </summary>
public partial class TfLogicPlayerDestruction : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "tf_logic_player_destruction";

    /// <summary>
    /// model of prop that drops from player on death
    /// </summary>
    public string? PropModelName { get; set; } = "models/flag/flag.mdl";

    /// <summary>
    /// sound when player drops prop
    /// </summary>
    public string? PropDropSound { get; set; }

    /// <summary>
    /// sound when player picks up prop
    /// </summary>
    public string? PropPickupSound { get; set; }

    /// <summary>
    /// Respawn times for Red
    /// </summary>
    public float RedRespawnTime { get; set; } = 10f;

    /// <summary>
    /// Respawn times for Blue
    /// </summary>
    public float BlueRespawnTime { get; set; } = 10f;

    /// <summary>
    /// The minimum points to win
    /// </summary>
    public int MinPoints { get; set; } = 10;

    /// <summary>
    /// How many points to increase the max points by per player
    /// </summary>
    public int PointsPerPlayer { get; set; } = 5;

    /// <summary>
    /// The amount of time from after max score is reached a team will win.
    /// </summary>
    public float FinaleLength { get; set; } = 30f;

    /// <summary>
    /// What res file to use for the HUD
    /// </summary>
    public string? ResFile { get; set; } = "resource/UI/HudObjectivePlayerDestruction.res";

    /// <summary>
    /// Length of time (in seconds) before a dropped flag resets.
    /// </summary>
    public int FlagResetDelay { get; set; } = 60;

    /// <summary>
    /// The distance for the team leader's ability to heal teammates.
    /// </summary>
    public int HealDistance { get; set; } = 450;

    /// <summary>Creates a new TfLogicPlayerDestruction</summary>
    public TfLogicPlayerDestruction() { }

    /// <summary>Creates a new TfLogicPlayerDestruction at the specified position</summary>
    public TfLogicPlayerDestruction(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "prop_model_name", PropModelName);
        WriteProperty(sb, indent, "prop_drop_sound", PropDropSound);
        WriteProperty(sb, indent, "prop_pickup_sound", PropPickupSound);
        WriteProperty(sb, indent, "red_respawn_time", RedRespawnTime, 10f);
        WriteProperty(sb, indent, "blue_respawn_time", BlueRespawnTime, 10f);
        WriteProperty(sb, indent, "min_points", MinPoints, 10);
        WriteProperty(sb, indent, "points_per_player", PointsPerPlayer, 5);
        WriteProperty(sb, indent, "finale_length", FinaleLength, 30f);
        WriteProperty(sb, indent, "res_file", ResFile);
        WriteProperty(sb, indent, "flag_reset_delay", FlagResetDelay, 60);
        WriteProperty(sb, indent, "heal_distance", HealDistance, 450);
    }
}
