// Manually created - base Source entity not in TF2 FGD
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// A prop_static is a non-moving, non-animating prop with pre-baked lighting.
/// Use for decorative geometry that doesn't move or change.
/// </summary>
public class PropStatic : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "prop_static";

    /// <summary>
    /// Path to the model file (e.g., "models/props_gameplay/resupply_locker.mdl")
    /// </summary>
    public string? Model { get; set; }

    /// <summary>
    /// Skin index to use on the model (0 = default)
    /// </summary>
    public int Skin { get; set; } = 0;

    /// <summary>
    /// Collision type for the prop
    /// </summary>
    public PropCollision Solid { get; set; } = PropCollision.VPhysics;

    /// <summary>
    /// Disable shadows cast by this prop
    /// </summary>
    public bool DisableShadows { get; set; } = false;

    /// <summary>
    /// Disable vertex lighting on this prop (use lightmap instead)
    /// </summary>
    public bool DisableVertexLighting { get; set; } = false;

    /// <summary>
    /// Disable self-shadowing with vertex lighting
    /// </summary>
    public bool DisableSelfShadowing { get; set; } = false;

    /// <summary>
    /// Disable per-vertex lighting for this prop
    /// </summary>
    public bool IgnoreNormals { get; set; } = false;

    /// <summary>
    /// Scale of the model (1.0 = normal, 2.0 = double size)
    /// </summary>
    public float ModelScale { get; set; } = 1.0f;

    /// <summary>
    /// Distance at which to fade out the prop (0 = don't fade)
    /// </summary>
    public float FadeDist { get; set; } = 0;

    /// <summary>
    /// Distance at which to start fading out the prop
    /// </summary>
    public float FadeMinDist { get; set; } = 0;

    /// <summary>
    /// Lightmap resolution scale (higher = better quality, more memory)
    /// </summary>
    public int LightmapResolutionX { get; set; } = 32;

    /// <summary>
    /// Lightmap resolution scale Y
    /// </summary>
    public int LightmapResolutionY { get; set; } = 32;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Fade out far (use distance fade)</summary>
    public bool FadeOutFar
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Generates lightmaps for this prop</summary>
    public bool UseLightmaps
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Creates a new PropStatic</summary>
    public PropStatic() { }

    /// <summary>Creates a new PropStatic at the specified position</summary>
    public PropStatic(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new PropStatic with model at the specified position</summary>
    public PropStatic(Vector3 origin, string model) : base(origin)
    {
        Model = model;
    }

    /// <summary>Creates a new PropStatic with model, position, and rotation</summary>
    public PropStatic(Vector3 origin, Vector3 angles, string model) : base(origin)
    {
        Model = model;
        Angles = angles;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "model", Model);
        WriteProperty(sb, indent, "skin", Skin, 0);
        WriteProperty(sb, indent, "solid", (int)Solid, (int)PropCollision.VPhysics);
        WriteProperty(sb, indent, "disableshadows", DisableShadows, false);
        WriteProperty(sb, indent, "disablevertexlighting", DisableVertexLighting, false);
        WriteProperty(sb, indent, "disableselfshadowing", DisableSelfShadowing, false);
        WriteProperty(sb, indent, "ignorenormals", IgnoreNormals, false);
        WriteProperty(sb, indent, "modelscale", ModelScale, 1.0f);
        WriteProperty(sb, indent, "fadedist", FadeDist, 0f);
        WriteProperty(sb, indent, "fademindist", FadeMinDist, 0f);
        WriteProperty(sb, indent, "lightmapresolutionx", LightmapResolutionX, 32);
        WriteProperty(sb, indent, "lightmapresolutiony", LightmapResolutionY, 32);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}

/// <summary>
/// Collision type for prop entities
/// </summary>
public enum PropCollision
{
    /// <summary>No collision</summary>
    None = 0,
    /// <summary>Bounding box collision</summary>
    BoundingBox = 2,
    /// <summary>VPhysics collision (use model's collision mesh)</summary>
    VPhysics = 6
}
