// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// TF2 Sniper Spot Hint for Bots
/// </summary>
public partial class BotHintSniperSpot : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "bot_hint_sniper_spot";

    /// <summary>
    /// Radius of hint influence.
    /// </summary>
    public float Radius { get; set; } = 100f;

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

    /// <summary>Creates a new BotHintSniperSpot</summary>
    public BotHintSniperSpot() { }

    /// <summary>Creates a new BotHintSniperSpot at the specified position</summary>
    public BotHintSniperSpot(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new BotHintSniperSpot at the specified position with team</summary>
    public BotHintSniperSpot(Vector3 origin, Team_4 team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "radius", Radius, 100f);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team_4.Red);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
