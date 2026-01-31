namespace VMFSharp;

/// <summary>
/// TF2 player bounding box dimensions for level design reference.
/// Use these when placing spawns, sizing doorways, and creating playable spaces.
/// </summary>
public static class PlayerDimensions
{
    /// <summary>Player width (X axis) - approximately 50 units</summary>
    public const float Width = 49f;
    
    /// <summary>Player depth (Y axis) - approximately 50 units</summary>
    public const float Depth = 49f;
    
    /// <summary>Player height when standing - approximately 83 units</summary>
    public const float HeightStanding = 83f;
    
    /// <summary>Player height when crouching - approximately 63 units</summary>
    public const float HeightCrouching = 63f;
    
    /// <summary>Player eye height when standing - approximately 75 units above feet</summary>
    public const float EyeHeightStanding = 75f;
    
    /// <summary>Player eye height when crouching - approximately 45 units above feet</summary>
    public const float EyeHeightCrouching = 45f;
    
    /// <summary>
    /// Minimum spawn height above floor to prevent players getting stuck.
    /// Spawns should be at least this high above the ground.
    /// </summary>
    public const float MinSpawnHeight = 8f;
    
    /// <summary>
    /// Recommended clearance from walls when placing spawns.
    /// Half player width + small margin.
    /// </summary>
    public const float SpawnWallClearance = 32f;
    
    /// <summary>
    /// Recommended spacing between spawn points.
    /// Player width + comfortable margin.
    /// </summary>
    public const float SpawnSpacing = 64f;
    
    /// <summary>
    /// Minimum doorway width for comfortable single-player passage.
    /// </summary>
    public const float MinDoorwayWidth = 64f;
    
    /// <summary>
    /// Recommended doorway width for comfortable passage.
    /// </summary>
    public const float RecommendedDoorwayWidth = 96f;
    
    /// <summary>
    /// Minimum ceiling height for standing players.
    /// </summary>
    public const float MinCeilingHeight = 96f;
    
    /// <summary>
    /// Recommended ceiling height for comfortable play.
    /// </summary>
    public const float RecommendedCeilingHeight = 128f;
    
    /// <summary>
    /// Maximum step height players can walk up without jumping.
    /// </summary>
    public const float MaxStepHeight = 18f;
    
    /// <summary>
    /// Approximate maximum jump height (without crouch-jump).
    /// </summary>
    public const float JumpHeight = 45f;
    
    /// <summary>
    /// Approximate maximum crouch-jump height.
    /// </summary>
    public const float CrouchJumpHeight = 72f;
}
