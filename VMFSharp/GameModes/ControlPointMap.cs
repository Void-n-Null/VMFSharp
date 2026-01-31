using VMFSharp.Entities;

namespace VMFSharp.GameModes;

/// <summary>
/// A map configured for Control Point game mode.
/// Supports both Attack/Defend (A/D) and symmetric 5CP layouts.
/// Validates that all required CP entities are present when building.
/// </summary>
public class ControlPointMap : GameModeMap
{
    /// <summary>
    /// The type of control point map this is.
    /// </summary>
    public ControlPointStyle Style { get; set; } = ControlPointStyle.Symmetric;

    /// <inheritdoc/>
    protected override void Validate(ValidationContext context)
    {
        base.Validate(context);

        // Team spawns (required for all team-based modes)
        RequireTeamSpawns(context);
        ValidateSpawnHeights(context);
        
        // Spawn rooms (recommended for all CP modes)
        WarnIfSpawnRoomsMissing(context);

        // CP-specific: Control Point Master (orchestrates the game)
        RequireEntity<TeamControlPointMaster>(context, "team_control_point_master");
        
        // CP-specific: At least one control point
        ValidateControlPoints(context);
        
        // CP-specific: Capture areas for each point
        ValidateCaptureAreas(context);
    }

    #region CP-Specific Validation Helpers

    private void RequireEntity<T>(ValidationContext context, string entityDescription) 
        where T : Entity
    {
        var entity = Entities.OfType<T>().FirstOrDefault();
        if (entity == null)
        {
            context.AddError($"Control Point map requires a {entityDescription} entity");
        }
    }

    private void ValidateControlPoints(ValidationContext context)
    {
        var points = Entities.OfType<TeamControlPoint>().ToList();
        
        if (points.Count == 0)
        {
            context.AddError("Control Point map requires at least one team_control_point entity");
            return;
        }

        // Check for unique indices
        var indices = points.Select(p => p.PointIndex).ToList();
        var duplicates = indices.GroupBy(i => i).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        
        if (duplicates.Count > 0)
        {
            context.AddError(
                $"Control points have duplicate PointIndex values: {string.Join(", ", duplicates)}. " +
                "Each control point must have a unique index.");
        }

        // Validate based on style
        switch (Style)
        {
            case ControlPointStyle.Symmetric:
                ValidateSymmetricLayout(context, points);
                break;
            case ControlPointStyle.AttackDefend:
                ValidateAttackDefendLayout(context, points);
                break;
        }
    }

    private void ValidateSymmetricLayout(ValidationContext context, List<TeamControlPoint> points)
    {
        // Symmetric maps typically have odd number of points (3 or 5)
        if (points.Count < 3)
        {
            context.AddWarning(
                $"Symmetric CP maps typically have at least 3 control points. Found {points.Count}.");
        }
        
        if (points.Count % 2 == 0)
        {
            context.AddWarning(
                $"Symmetric CP maps typically have an odd number of points (3 or 5). Found {points.Count}.");
        }

        // Check that middle point(s) are neutral
        var middleIndex = points.Count / 2;
        var middlePoint = points.FirstOrDefault(p => p.PointIndex == middleIndex);
        
        if (middlePoint != null && middlePoint.PointDefaultOwner != PointDefaultOwner.Neither)
        {
            context.AddWarning(
                $"In symmetric CP maps, the middle point (index {middleIndex}) should typically start neutral. " +
                $"Currently set to {middlePoint.PointDefaultOwner}.");
        }
    }

    private void ValidateAttackDefendLayout(ValidationContext context, List<TeamControlPoint> points)
    {
        // A/D maps should have all points owned by defending team
        var neutralPoints = points.Where(p => p.PointDefaultOwner == PointDefaultOwner.Neither).ToList();
        
        if (neutralPoints.Count > 0)
        {
            context.AddWarning(
                $"Attack/Defend CP maps typically have all points owned by the defending team at round start. " +
                $"Found {neutralPoints.Count} neutral point(s).");
        }

        // Check for locked points (typical in A/D)
        var lockedPoints = points.Where(p => p.PointStartLocked == CtfOvertime.Yes).ToList();
        
        if (lockedPoints.Count == 0 && points.Count > 1)
        {
            context.AddWarning(
                "Attack/Defend maps with multiple points typically lock later points until earlier ones are captured. " +
                "Consider setting PointStartLocked on subsequent points.");
        }
    }

    private void ValidateCaptureAreas(ValidationContext context)
    {
        var points = Entities.OfType<TeamControlPoint>().ToList();
        var areas = Entities.OfType<TriggerCaptureArea>().ToList();

        if (areas.Count == 0)
        {
            context.AddError("Control Point map requires at least one trigger_capture_area entity");
            return;
        }

        // Each capture area should have geometry
        foreach (var area in areas)
        {
            RequireBrushGeometry(context, area, $"trigger_capture_area (linked to {area.AreaCapPoint ?? "unknown"})");
            
            if (string.IsNullOrEmpty(area.AreaCapPoint))
            {
                context.AddWarning(
                    "A trigger_capture_area has no AreaCapPoint set. " +
                    "It should be linked to a team_control_point targetname.");
            }
        }

        // Check that each control point has a corresponding capture area
        foreach (var point in points)
        {
            if (string.IsNullOrEmpty(point.Targetname))
            {
                context.AddError(
                    $"Control point at index {point.PointIndex} has no targetname. " +
                    "Each control point needs a targetname to link to its capture area.");
                continue;
            }

            var matchingArea = areas.FirstOrDefault(a => a.AreaCapPoint == point.Targetname);
            if (matchingArea == null)
            {
                context.AddError(
                    $"Control point '{point.Targetname}' (index {point.PointIndex}) has no matching trigger_capture_area. " +
                    "Create a trigger_capture_area with AreaCapPoint set to this point's targetname.");
            }
        }
    }

    #endregion
}

/// <summary>
/// The layout style of a control point map.
/// </summary>
public enum ControlPointStyle
{
    /// <summary>
    /// Symmetric map where both teams start with equal territory (5CP, 3CP).
    /// Middle point starts neutral.
    /// </summary>
    Symmetric,
    
    /// <summary>
    /// Attack/Defend map where one team defends all points.
    /// Attackers must capture points in sequence.
    /// </summary>
    AttackDefend
}
