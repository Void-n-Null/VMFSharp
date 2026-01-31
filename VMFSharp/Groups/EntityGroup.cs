using System.Numerics;
using VMFSharp.Entities;

namespace VMFSharp.Groups;

/// <summary>
/// Base class for groups of related entities that work together.
/// Groups can be placed at a position and all contained entities will be offset accordingly.
/// Use this to create reusable prefab-like structures (e.g., KOTH control points, spawn rooms).
/// </summary>
public abstract class EntityGroup
{
    /// <summary>
    /// Position offset applied to all entities in this group.
    /// Set via Place() method.
    /// </summary>
    public Vector3 Position { get; protected set; } = Vector3.Zero;
    
    /// <summary>
    /// Rotation offset applied to all entities (yaw only for simplicity).
    /// </summary>
    public float Rotation { get; protected set; } = 0;
    
    /// <summary>
    /// Prefix added to all targetnames in this group to avoid conflicts.
    /// </summary>
    public string NamePrefix { get; set; } = "";
    
    /// <summary>
    /// Suffix added to all targetnames in this group.
    /// </summary>
    public string NameSuffix { get; set; } = "";
    
    /// <summary>
    /// All entities contained in this group.
    /// </summary>
    protected List<Entity> Entities { get; } = new();
    
    /// <summary>
    /// All world brushes (solids) contained in this group.
    /// </summary>
    protected List<Solid> Solids { get; } = new();

    /// <summary>
    /// Places the group at the specified position.
    /// </summary>
    public EntityGroup At(Vector3 position)
    {
        Position = position;
        return this;
    }
    
    /// <summary>
    /// Places the group at the specified position with rotation.
    /// </summary>
    public EntityGroup At(Vector3 position, float yawRotation)
    {
        Position = position;
        Rotation = yawRotation;
        return this;
    }
    
    /// <summary>
    /// Sets a name prefix for all targetnames in this group.
    /// </summary>
    public EntityGroup WithPrefix(string prefix)
    {
        NamePrefix = prefix;
        return this;
    }
    
    /// <summary>
    /// Sets a name suffix for all targetnames in this group.
    /// </summary>
    public EntityGroup WithSuffix(string suffix)
    {
        NameSuffix = suffix;
        return this;
    }

    /// <summary>
    /// Builds and returns all entities for this group, applying position offset and name prefixes.
    /// Override this in derived classes to define the group's entities.
    /// </summary>
    public abstract void Build();
    
    /// <summary>
    /// Gets all entities after building. Call Build() first.
    /// </summary>
    public IReadOnlyList<Entity> GetEntities() => Entities;
    
    /// <summary>
    /// Gets all world solids after building. Call Build() first.
    /// </summary>
    public IReadOnlyList<Solid> GetSolids() => Solids;

    /// <summary>
    /// Adds this group's entities and solids to a map.
    /// </summary>
    public void AddToMap(Map map)
    {
        Build();
        map.Entities.AddRange(Entities);
        map.Solids.AddRange(Solids);
    }

    #region Helper Methods for Building

    /// <summary>
    /// Transforms a local position to world position based on group placement.
    /// </summary>
    protected Vector3 TransformPosition(Vector3 localPos)
    {
        if (Rotation == 0)
            return localPos + Position;
        
        // Rotate around Y axis (yaw)
        var rad = Rotation * MathF.PI / 180f;
        var cos = MathF.Cos(rad);
        var sin = MathF.Sin(rad);
        
        var rotatedX = localPos.X * cos - localPos.Y * sin;
        var rotatedY = localPos.X * sin + localPos.Y * cos;
        
        return new Vector3(rotatedX, rotatedY, localPos.Z) + Position;
    }
    
    /// <summary>
    /// Transforms a local rotation (yaw) to world rotation.
    /// </summary>
    protected float TransformYaw(float localYaw)
    {
        return (localYaw + Rotation) % 360f;
    }
    
    /// <summary>
    /// Creates a transformed Vector3 angles with adjusted yaw.
    /// </summary>
    protected Vector3 TransformAngles(Vector3 localAngles)
    {
        return new Vector3(localAngles.X, TransformYaw(localAngles.Y), localAngles.Z);
    }
    
    /// <summary>
    /// Applies the name prefix/suffix to a targetname.
    /// </summary>
    protected string TransformName(string baseName)
    {
        if (string.IsNullOrEmpty(baseName))
            return baseName;
        return $"{NamePrefix}{baseName}{NameSuffix}";
    }
    
    /// <summary>
    /// Adds an entity to the group, applying position transform and name prefix.
    /// </summary>
    protected T AddEntity<T>(T entity) where T : Entity
    {
        entity.Origin = TransformPosition(entity.Origin);
        entity.Angles = TransformAngles(entity.Angles);
        
        if (!string.IsNullOrEmpty(entity.Targetname))
            entity.Targetname = TransformName(entity.Targetname);
        
        // Transform connection target names
        foreach (var conn in entity.Connections)
        {
            conn.TargetEntity = TransformName(conn.TargetEntity);
        }
        
        Entities.Add(entity);
        return entity;
    }
    
    /// <summary>
    /// Adds a brush entity to the group, transforming its geometry.
    /// </summary>
    protected T AddBrushEntity<T>(T entity, Vector3 min, Vector3 max, string material = "TOOLS/TOOLSTRIGGER") where T : BrushEntity
    {
        var transformedMin = TransformPosition(min);
        var transformedMax = TransformPosition(max);
        
        // Ensure min < max after rotation
        var actualMin = new Vector3(
            MathF.Min(transformedMin.X, transformedMax.X),
            MathF.Min(transformedMin.Y, transformedMax.Y),
            MathF.Min(transformedMin.Z, transformedMax.Z));
        var actualMax = new Vector3(
            MathF.Max(transformedMin.X, transformedMax.X),
            MathF.Max(transformedMin.Y, transformedMax.Y),
            MathF.Max(transformedMin.Z, transformedMax.Z));
        
        entity.Solids.Add(EntityBrush.CreateBox(actualMin, actualMax, material));
        
        if (!string.IsNullOrEmpty(entity.Targetname))
            entity.Targetname = TransformName(entity.Targetname);
        
        // Transform connection target names
        foreach (var conn in entity.Connections)
        {
            conn.TargetEntity = TransformName(conn.TargetEntity);
        }
        
        Entities.Add(entity);
        return entity;
    }
    
    /// <summary>
    /// Adds a world solid to the group.
    /// </summary>
    protected Solid AddSolid(Vector3 min, Vector3 max, string material)
    {
        var transformedMin = TransformPosition(min);
        var transformedMax = TransformPosition(max);
        
        var actualMin = new Vector3(
            MathF.Min(transformedMin.X, transformedMax.X),
            MathF.Min(transformedMin.Y, transformedMax.Y),
            MathF.Min(transformedMin.Z, transformedMax.Z));
        var actualMax = new Vector3(
            MathF.Max(transformedMin.X, transformedMax.X),
            MathF.Max(transformedMin.Y, transformedMax.Y),
            MathF.Max(transformedMin.Z, transformedMax.Z));
        
        var solid = Brush.CreateBox(actualMin, actualMax, material);
        Solids.Add(solid);
        return solid;
    }

    #endregion
}
