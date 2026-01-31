// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Removes buildings, grenades, etc., from the world and forces all players to respawn  (without being killed).
/// </summary>
public partial class GameForcerespawn : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "game_forcerespawn";

    /// <summary>Creates a new GameForcerespawn</summary>
    public GameForcerespawn() { }

    /// <summary>Creates a new GameForcerespawn at the specified position</summary>
    public GameForcerespawn(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
    }
}
