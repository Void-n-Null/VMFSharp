using VMFSharp.Entities;

namespace VMFSharp.GameModes;

/// <summary>
/// A map configured for King of the Hill game mode.
/// Validates that all required KOTH entities are present when building.
/// </summary>
public class KOTHMap : GameModeMap
{
    /// <inheritdoc/>
    protected override void Validate(ValidationContext context)
    {
        base.Validate(context);

        // Team spawns (required for all team-based modes)
        RequireTeamSpawns(context);
        ValidateSpawnHeights(context);
        
        // Spawn rooms (optional for KOTH, but recommended)
        WarnIfSpawnRoomsMissing(context);

        // KOTH-specific: Logic entity (tells the game this is KOTH)
        RequireEntity<TfLogicKoth>(context, "tf_logic_koth");
        
        // KOTH-specific: Control point (neutral ownership)
        RequireControlPoint(context);
        
        // KOTH-specific: Capture area with geometry
        RequireCaptureArea(context);
    }

    #region KOTH-Specific Validation Helpers

    private void RequireEntity<T>(ValidationContext context, string entityDescription) 
        where T : Entity
    {
        var entity = Entities.OfType<T>().FirstOrDefault();
        if (entity == null)
        {
            context.AddError($"KOTH requires a {entityDescription} entity");
        }
    }

    private void RequireControlPoint(ValidationContext context)
    {
        var cp = Entities.OfType<TeamControlPoint>().FirstOrDefault();
        if (cp == null)
        {
            context.AddError("KOTH requires a team_control_point entity");
        }
        else if (cp.PointDefaultOwner != PointDefaultOwner.Neither)
        {
            context.AddWarning(
                $"KOTH control point should have PointDefaultOwner = Neither (currently {cp.PointDefaultOwner}). " +
                "The point should start neutral so either team can capture it.");
        }
    }

    private void RequireCaptureArea(ValidationContext context)
    {
        var area = Entities.OfType<TriggerCaptureArea>().FirstOrDefault();
        if (area == null)
        {
            context.AddError("KOTH requires a trigger_capture_area entity");
        }
        else
        {
            RequireBrushGeometry(context, area, "trigger_capture_area");
            
            // Check that it's linked to a control point
            if (string.IsNullOrEmpty(area.AreaCapPoint))
            {
                context.AddWarning(
                    "trigger_capture_area should have AreaCapPoint set to link to the team_control_point");
            }
        }
    }

    #endregion
}
