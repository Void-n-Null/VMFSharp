using VMFSharp.Entities;

namespace VMFSharp.GameModes;

/// <summary>
/// A map configured for Arena game mode.
/// Arena features no respawning - last team standing wins (or capture the point).
/// Validates that all required Arena entities are present when building.
/// </summary>
public class ArenaMap : GameModeMap
{
    /// <inheritdoc/>
    protected override void Validate(ValidationContext context)
    {
        base.Validate(context);

        // Team spawns (required - but no respawning in Arena)
        RequireTeamSpawns(context);
        ValidateSpawnHeights(context);
        
        // Spawn rooms - Arena doesn't need them since there's no respawning
        // but warn if they exist without regenerate (players spawn once)
        ValidateArenaSpawnRooms(context);

        // Arena-specific: Logic entity (tells the game this is Arena)
        RequireEntity<TfLogicArena>(context, "tf_logic_arena");
        
        // Arena-specific: Optional capture point (for tiebreaker)
        ValidateArenaControlPoint(context);
    }

    #region Arena-Specific Validation Helpers

    private void RequireEntity<T>(ValidationContext context, string entityDescription) 
        where T : Entity
    {
        var entity = Entities.OfType<T>().FirstOrDefault();
        if (entity == null)
        {
            context.AddError($"Arena map requires a {entityDescription} entity");
        }
    }

    private void ValidateArenaSpawnRooms(ValidationContext context)
    {
        var respawnRooms = Entities.OfType<FuncRespawnroom>().ToList();
        var regenerates = Entities.OfType<FuncRegenerate>().ToList();
        
        // Arena doesn't require spawn rooms since there's no respawning
        // But if they exist, they should have regenerate for the initial spawn
        if (respawnRooms.Count > 0 && regenerates.Count == 0)
        {
            context.AddWarning(
                "Arena map has func_respawnroom but no func_regenerate. " +
                "While Arena has no respawning, players benefit from regeneration at round start.");
        }
    }

    private void ValidateArenaControlPoint(ValidationContext context)
    {
        var arenaLogic = Entities.OfType<TfLogicArena>().FirstOrDefault();
        var controlPoint = Entities.OfType<TeamControlPoint>().FirstOrDefault();
        var captureArea = Entities.OfType<TriggerCaptureArea>().FirstOrDefault();
        
        // Control point is optional in Arena (can be pure elimination)
        // But if there's a control point, validate it properly
        if (controlPoint != null)
        {
            // Arena control points should be neutral
            if (controlPoint.PointDefaultOwner != PointDefaultOwner.Neither)
            {
                context.AddWarning(
                    "Arena control point should be neutral (PointDefaultOwner = Neither). " +
                    $"Currently set to {controlPoint.PointDefaultOwner}.");
            }
            
            // Should have a capture area
            if (captureArea == null)
            {
                context.AddError(
                    "Arena map has team_control_point but no trigger_capture_area. " +
                    "Add a trigger_capture_area linked to the control point.");
            }
            else
            {
                RequireBrushGeometry(context, captureArea, "trigger_capture_area");
                
                if (string.IsNullOrEmpty(captureArea.AreaCapPoint))
                {
                    context.AddWarning(
                        "trigger_capture_area should have AreaCapPoint set to link to the team_control_point");
                }
            }
            
            // Arena control points typically start locked
            if (controlPoint.PointStartLocked != CtfOvertime.Yes)
            {
                context.AddWarning(
                    "Arena control points typically start locked and unlock after a delay. " +
                    "Consider setting PointStartLocked = Yes and using tf_logic_arena's CapEnableDelay.");
            }
        }
        else if (captureArea != null)
        {
            context.AddError(
                "Arena map has trigger_capture_area but no team_control_point. " +
                "Add a team_control_point and link it to the capture area.");
        }
        else
        {
            // No control point - pure elimination mode
            context.AddWarning(
                "Arena map has no control point. This is valid (pure elimination mode) " +
                "but most Arena maps include a tiebreaker capture point that unlocks after a delay.");
        }
    }

    #endregion
}
