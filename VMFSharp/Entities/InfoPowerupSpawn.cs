// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Powerup spawn location. Only one of each type of Powerup will spawn in a game, so some Powerup spawn locations may not be used in some rounds. Locations and Powerup types are chosen at random. Will only spawn if tf_powerup_mode is set
/// </summary>
public partial class InfoPowerupSpawn : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "info_powerup_spawn";

    /// <summary>
    /// Teams can own spawn points. When Powerups are dropped, they resposition themselves after timing out. They will try to pick a spawn point based on what team designation they had when they repositioned. Set to Everyone to have no team bias in spawn positioning
    /// </summary>
    public Team_2 Team { get; set; } = Team_2.Everyone;

    /// <summary>Creates a new InfoPowerupSpawn</summary>
    public InfoPowerupSpawn() { }

    /// <summary>Creates a new InfoPowerupSpawn at the specified position</summary>
    public InfoPowerupSpawn(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new InfoPowerupSpawn at the specified position with team</summary>
    public InfoPowerupSpawn(Vector3 origin, Team_2 team) : base(origin)
    {
        Team = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "team", Team, Team_2.Everyone);
    }
}
