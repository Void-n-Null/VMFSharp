// Auto-generated from FGD file
using System.Numerics;
using System.Text;

namespace VMFSharp.Entities;

/// <summary>
/// Engineer suggested build area.
/// </summary>
public partial class FuncSuggestedBuild : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_suggested_build";

    /// <summary>
    /// Suggested object to build in this area.
    /// </summary>
    public ObjectType ObjectType { get; set; } = ObjectType.Any;

    /// <summary>
    /// If this is not empty, the built object must face the point this entity is at.
    /// </summary>
    public string? FaceEntity { get; set; }

    /// <summary>
    /// If the 'must face entity' property is set, this is the tolerance aka field-of-view when facing that entity (in degrees).
    /// </summary>
    public float FaceEntityFov { get; set; } = 90f;

    /// <summary>
    /// Team
    /// </summary>
    public Team TeamNum { get; set; } = Team.Any;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Built Object Never Dies</summary>
    public bool BuiltObjectNeverDies
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Creates a new FuncSuggestedBuild</summary>
    public FuncSuggestedBuild() { }

    /// <summary>Creates a new FuncSuggestedBuild at the specified position</summary>
    public FuncSuggestedBuild(Vector3 origin) : base(origin) { }

    /// <summary>Creates a new FuncSuggestedBuild at the specified position with team</summary>
    public FuncSuggestedBuild(Vector3 origin, Team team) : base(origin)
    {
        TeamNum = team;
    }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "object_type", ObjectType, ObjectType.Any);
        WriteProperty(sb, indent, "face_entity", FaceEntity);
        WriteProperty(sb, indent, "face_entity_fov", FaceEntityFov, 90f);
        WriteProperty(sb, indent, "TeamNum", TeamNum, Team.Any);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
