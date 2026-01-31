using VMFSharp.Entities;

namespace VMFSharp.GameModes;

/// <summary>
/// Context for collecting validation errors during map validation.
/// </summary>
public class ValidationContext
{
    private readonly List<string> _errors = new();
    private readonly List<string> _warnings = new();

    /// <summary>All validation errors (will prevent map from building)</summary>
    public IReadOnlyList<string> Errors => _errors;
    
    /// <summary>All validation warnings (informational, won't prevent building)</summary>
    public IReadOnlyList<string> Warnings => _warnings;
    
    /// <summary>Whether validation passed (no errors)</summary>
    public bool IsValid => _errors.Count == 0;
    
    /// <summary>Total issue count (errors + warnings)</summary>
    public int TotalIssues => _errors.Count + _warnings.Count;

    /// <summary>Add a validation error</summary>
    public void AddError(string message) => _errors.Add(message);
    
    /// <summary>Add a validation warning</summary>
    public void AddWarning(string message) => _warnings.Add(message);

    /// <summary>Get all issues (errors first, then warnings)</summary>
    public IEnumerable<string> GetAllIssues()
    {
        foreach (var error in _errors) yield return error;
        foreach (var warning in _warnings) yield return $"Warning: {warning}";
    }
}

/// <summary>
/// Base class for game mode-specific maps with validation.
/// Inherit from this to create validated maps for specific game modes.
/// </summary>
public abstract class GameModeMap : Map
{
    /// <summary>
    /// Validates and builds the VMF output.
    /// Throws if validation fails.
    /// </summary>
    public override string ToVmf()
    {
        var context = new ValidationContext();
        Validate(context);
        
        if (!context.IsValid)
        {
            throw new InvalidOperationException(
                $"{GetType().Name} validation failed with {context.Errors.Count} error(s):\n" +
                string.Join("\n", context.GetAllIssues().Select((e, i) => $"  {i + 1}. {e}")));
        }
        
        return base.ToVmf();
    }

    /// <summary>
    /// Override to add game mode-specific validation rules.
    /// Call base.Validate(context) to include common validations.
    /// </summary>
    protected virtual void Validate(ValidationContext context)
    {
        // Base class has no validations - subclasses add their own
    }

    /// <summary>
    /// Tries to validate the map without throwing.
    /// </summary>
    public bool TryValidate(out List<string> errors)
    {
        var context = new ValidationContext();
        Validate(context);
        errors = context.GetAllIssues().ToList();
        return context.IsValid;
    }

    #region Core Validation Helpers

    /// <summary>
    /// Gets the TeamNum property from an entity if it has one.
    /// </summary>
    private static Team? GetTeamNum(Entity entity)
    {
        var prop = entity.GetType().GetProperty("TeamNum");
        if (prop != null && prop.PropertyType == typeof(Team))
        {
            return (Team?)prop.GetValue(entity);
        }
        return null;
    }

    /// <summary>
    /// Validates that a brush entity has geometry.
    /// </summary>
    protected void RequireBrushGeometry(ValidationContext context, BrushEntity? entity, string description)
    {
        if (entity != null && entity.Solids.Count == 0)
        {
            context.AddError($"{description} has no brush geometry - use EntityBrush.CreateBox()");
        }
    }

    #endregion

    #region Single-Team Validation (for asymmetric modes or specific checks)

    /// <summary>
    /// Validates that an entity of type T exists for the specified team.
    /// </summary>
    protected void RequireEntityForTeam<T>(ValidationContext context, Team team, string entityDescription) 
        where T : Entity
    {
        var entity = Entities.OfType<T>().FirstOrDefault(e => GetTeamNum(e) == team);
        if (entity == null)
        {
            context.AddError($"Requires {entityDescription} for {team} team");
        }
    }

    /// <summary>
    /// Validates that a brush entity of type T exists for the specified team with geometry.
    /// </summary>
    protected void RequireBrushEntityForTeam<T>(ValidationContext context, Team team, string entityDescription) 
        where T : BrushEntity
    {
        var entity = Entities.OfType<T>().FirstOrDefault(e => GetTeamNum(e) == team);
        if (entity == null)
        {
            context.AddError($"Requires {entityDescription} for {team} team");
        }
        else
        {
            RequireBrushGeometry(context, entity, $"{team} team {entityDescription}");
        }
    }

    #endregion

    #region Both-Teams Validation (handles Red and Blue in one call)

    /// <summary>
    /// Validates that an entity of type T exists for both Red and Blue teams.
    /// </summary>
    protected void RequireForBothTeams<T>(ValidationContext context, string entityDescription) 
        where T : Entity
    {
        RequireEntityForTeam<T>(context, Team.Red, entityDescription);
        RequireEntityForTeam<T>(context, Team.Blue, entityDescription);
    }

    /// <summary>
    /// Validates that a brush entity of type T exists for both Red and Blue teams with geometry.
    /// </summary>
    protected void RequireBrushEntityForBothTeams<T>(ValidationContext context, string entityDescription) 
        where T : BrushEntity
    {
        RequireBrushEntityForTeam<T>(context, Team.Red, entityDescription);
        RequireBrushEntityForTeam<T>(context, Team.Blue, entityDescription);
    }

    #endregion

    #region Spawn Validation

    /// <summary>
    /// Validates that at least one spawn exists for the specified team.
    /// </summary>
    protected void RequireTeamSpawn(ValidationContext context, Team team)
    {
        var count = Entities.OfType<InfoPlayerTeamspawn>().Count(e => e.TeamNum == team);
        if (count == 0)
        {
            context.AddError($"Requires at least one info_player_teamspawn for {team} team");
        }
    }

    /// <summary>
    /// Validates spawns for both Red and Blue teams.
    /// </summary>
    protected void RequireTeamSpawns(ValidationContext context)
    {
        RequireTeamSpawn(context, Team.Red);
        RequireTeamSpawn(context, Team.Blue);
    }

    /// <summary>
    /// Validates that all spawns are above the minimum height.
    /// </summary>
    protected void ValidateSpawnHeights(ValidationContext context, float minHeight = 8f)
    {
        foreach (var spawn in Entities.OfType<InfoPlayerTeamspawn>())
        {
            if (spawn.Origin.Z < minHeight)
            {
                context.AddWarning(
                    $"{spawn.ClassName} at ({spawn.Origin.X}, {spawn.Origin.Y}, {spawn.Origin.Z}) " +
                    $"may be too low. Spawns should be at least {minHeight} units above the floor.");
            }
        }
    }

    #endregion

    #region Spawn Room Validation (optional - call from subclass if needed)

    /// <summary>
    /// Validates complete spawn room setup for both teams.
    /// Includes: func_respawnroom (with geometry) and func_regenerate (with geometry).
    /// Call this from your Validate() override if your game mode requires spawn rooms.
    /// </summary>
    protected void ValidateSpawnRooms(ValidationContext context)
    {
        RequireBrushEntityForBothTeams<FuncRespawnroom>(context, "func_respawnroom");
        RequireBrushEntityForBothTeams<FuncRegenerate>(context, "func_regenerate");
    }

    /// <summary>
    /// Warns (doesn't error) if spawns exist without corresponding spawn room entities.
    /// Use this for game modes where spawn rooms are recommended but not required.
    /// </summary>
    protected void WarnIfSpawnRoomsMissing(ValidationContext context)
    {
        foreach (var team in new[] { Team.Red, Team.Blue })
        {
            var spawns = Entities.OfType<InfoPlayerTeamspawn>().Where(e => e.TeamNum == team).ToList();
            var rooms = Entities.OfType<FuncRespawnroom>().Where(e => e.TeamNum == team).ToList();
            var regens = Entities.OfType<FuncRegenerate>().Where(e => e.TeamNum == team).ToList();
            
            if (spawns.Count > 0 && rooms.Count == 0)
            {
                context.AddWarning(
                    $"{team} team has {spawns.Count} spawn(s) but no func_respawnroom. " +
                    "Players may be vulnerable to enemy attack while spawning.");
            }
            
            if (rooms.Count > 0 && regens.Count == 0)
            {
                context.AddWarning(
                    $"{team} team has func_respawnroom but no func_regenerate. " +
                    "Players won't regenerate health/ammo in spawn.");
            }
        }
    }

    #endregion
}
