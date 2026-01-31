using VMFSharp.Entities;

namespace VMFSharp.GameModes;

/// <summary>
/// A map configured for Capture The Flag game mode.
/// Validates that all required CTF entities are present when building.
/// </summary>
public class CTFMap : GameModeMap
{
    /// <inheritdoc/>
    protected override void Validate(ValidationContext context)
    {
        base.Validate(context);

        // Team spawns (required for all team-based modes)
        RequireTeamSpawns(context);
        ValidateSpawnHeights(context);
        
        // Spawn rooms (func_respawnroom + func_regenerate)
        ValidateSpawnRooms(context);

        // CTF-specific: Flags and capture zones
        RequireForBothTeams<ItemTeamflag>(context, "item_teamflag");
        RequireBrushEntityForBothTeams<FuncCapturezone>(context, "func_capturezone");
    }
}
