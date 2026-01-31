// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Respawn Override
/// </summary>
public partial class TriggerPlayerRespawnOverride : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "trigger_player_respawn_override";

    /// <summary>
    /// The number of seconds before players that die inside the volume of this trigger can respawn.  Setting -1 will allow the game to decide.
    /// </summary>
    public float RespawnTime { get; set; } = -1f;

    /// <summary>
    /// The name of the player team spawn(s) to use when a player dies in this volume.
    /// </summary>
    public string? RespawnName { get; set; }

    /// <summary>Creates a new TriggerPlayerRespawnOverride</summary>
    public TriggerPlayerRespawnOverride() { }

    /// <summary>Creates a new TriggerPlayerRespawnOverride at the specified position</summary>
    public TriggerPlayerRespawnOverride(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "RespawnTime", RespawnTime, -1f);
        WriteProperty(sb, indent, "RespawnName", RespawnName);
    }
}
