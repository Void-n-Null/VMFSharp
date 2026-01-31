using System.Numerics;
using VMFSharp.Entities;

namespace VMFSharp.Groups;

/// <summary>
/// A resupply locker setup with prop_dynamic and func_regenerate trigger.
/// Based on the ABS Prefabs resupply locker.
/// </summary>
public class ResupplyLocker : EntityGroup
{
    /// <summary>
    /// The team this locker belongs to.
    /// </summary>
    public Team Team { get; set; } = Team.Red;
    
    /// <summary>
    /// Size of the regenerate trigger in X dimension.
    /// Default matches the locker prop size.
    /// </summary>
    public float TriggerWidth { get; set; } = 96f;
    
    /// <summary>
    /// Size of the regenerate trigger in Y dimension.
    /// Default matches the locker prop size.
    /// </summary>
    public float TriggerDepth { get; set; } = 96f;
    
    /// <summary>
    /// Height of the regenerate trigger.
    /// </summary>
    public float TriggerHeight { get; set; } = 128f;
    
    /// <summary>
    /// Whether to include the visual locker prop.
    /// Set to false if you're using custom geometry.
    /// </summary>
    public bool IncludeProp { get; set; } = true;
    
    /// <summary>
    /// The facing direction of the locker (yaw angle).
    /// 0 = +X, 90 = +Y, 180 = -X, 270 = -Y
    /// </summary>
    public float FacingYaw { get; set; } = 270f;

    /// <summary>
    /// Creates a new ResupplyLocker for the specified team.
    /// </summary>
    public ResupplyLocker(Team team)
    {
        Team = team;
        NamePrefix = team == Team.Red ? "locker_red_" : "locker_blu_";
    }
    
    /// <summary>
    /// Creates a new ResupplyLocker defaulting to Red team.
    /// </summary>
    public ResupplyLocker() : this(Team.Red) { }

    /// <inheritdoc/>
    public override void Build()
    {
        Entities.Clear();
        Solids.Clear();
        
        var halfWidth = TriggerWidth / 2f;
        var halfDepth = TriggerDepth / 2f;
        
        // Locker prop (facing the specified direction)
        if (IncludeProp)
        {
            var prop = new PropDynamic(
                TransformPosition(new Vector3(0, -16.44f, 0.16f)),
                "models/props_gameplay/resupply_locker.mdl")
            {
                Targetname = TransformName("prop"),
                Angles = TransformAngles(new Vector3(0, FacingYaw, 0)),
                Solid = PropCollision.VPhysics,
                DisableShadows = true
            };
            Entities.Add(prop);
        }
        
        // Regenerate trigger
        var regen = new FuncRegenerate
        {
            TeamNum = Team,
            Associatedmodel = IncludeProp ? TransformName("prop") : null
        };
        
        // Create trigger brush centered on the locker - properly rotated
        var localMin = new Vector3(-halfWidth, -halfDepth, 0);
        var localMax = new Vector3(halfWidth, halfDepth, TriggerHeight);
        
        regen.Solids.Add(EntityBrush.CreateTransformedBox(
            localMin, localMax, Position, Rotation, "TOOLS/TOOLSTRIGGER"));
        
        Entities.Add(regen);
    }
    
    /// <summary>
    /// Creates a Red team resupply locker at the specified position.
    /// </summary>
    public static ResupplyLocker Red(Vector3 position, float facingYaw = 270f)
    {
        var locker = new ResupplyLocker(Team.Red) { FacingYaw = facingYaw };
        locker.At(position);
        return locker;
    }
    
    /// <summary>
    /// Creates a Blue team resupply locker at the specified position.
    /// </summary>
    public static ResupplyLocker Blue(Vector3 position, float facingYaw = 270f)
    {
        var locker = new ResupplyLocker(Team.Blue) { FacingYaw = facingYaw };
        locker.At(position);
        return locker;
    }
}
