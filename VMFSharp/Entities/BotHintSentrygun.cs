// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// TF2 Sentry Gun Placement Hint for Bots
/// </summary>
public partial class BotHintSentrygun : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "bot_hint_sentrygun";

    /// <summary>
    /// Default animation sequence for the model to be playing after spawning.
    /// </summary>
    public int Sequence { get; set; } = 5;

    /// <summary>
    /// If set, Engineer bots using this hint will stay here instead of destroying their equipment and moving up as the scenario changes.
    /// </summary>
    public CtfOvertime Sticky { get; set; } = CtfOvertime.No;

    /// <summary>
    /// Team
    /// </summary>
    public Team_4 TeamNum { get; set; } = Team_4.Red;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Invulnerable</summary>
    public bool Invulnerable
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Creates a new BotHintSentrygun</summary>
    public BotHintSentrygun() { }

    /// <summary>Creates a new BotHintSentrygun at the specified position</summary>
    public BotHintSentrygun(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new BotHintSentrygun at the specified position with team</summary>
    public BotHintSentrygun(Vector3 origin, Team_4 team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "sequence", Sequence, 5);
        WriteProperty(sb, indent, "sticky", Sticky, CtfOvertime.No);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team_4.Red);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
