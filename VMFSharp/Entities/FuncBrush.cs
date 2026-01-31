// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// An brush built entity with various features.
/// </summary>
public partial class FuncBrush : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_brush";

    /// <summary>
    /// The minimum level of ambient light that hits this brush.
    /// </summary>
    public string? Minlight { get; set; }

    /// <summary>
    /// Used to control the solidity/collision of these brushes.
    /// </summary>
    public Solidity Solidity { get; set; } = Solidity.Toggle;

    /// <summary>
    /// If an NPC classname is specified here, NPCs of that type won't collide with these brushes. In Episodic, you may also specify an individual entity's name.
    /// </summary>
    public string? Excludednpc { get; set; }

    /// <summary>
    /// If set, then the excluded NPC class will consider this brush solid, and all other NPC classes will consider it non-solid.
    /// </summary>
    public StartDisabled InvertExclusion { get; set; } = StartDisabled.No;

    /// <summary>
    /// Set this if this brush is in heirarchy with a moving object of some kind, and the player can stand on this brush.
    /// </summary>
    public StartDisabled Solidbsp { get; set; } = StartDisabled.No;

    /// <summary>
    /// Set this if this brush casts lightmap shadows.
    /// </summary>
    public StartDisabled VradBrushCastShadows { get; set; } = StartDisabled.No;

    /// <summary>
    /// Name(s) of script files that are executed after all entities have spawned.
    /// </summary>
    public string? Vscripts { get; set; }

    /// <summary>
    /// Name of a function in this entity's script scope which will be called automatically.
    /// </summary>
    public string? Thinkfunction { get; set; }

    /// <summary>
    /// The name of this entity's parent in the movement hierarchy. Entities with parents move with their parent.
    /// </summary>
    public string? Parentname { get; set; }

    /// <summary>
    /// Used to set a non-standard rendering mode on this entity. See also 'FX Amount' and 'FX Color'.
    /// </summary>
    public Rendermode Rendermode { get; set; } = Rendermode.Normal;

    /// <summary>
    /// The FX amount is used by the selected Render Mode.
    /// </summary>
    public int Renderamt { get; set; } = 255;

    /// <summary>
    /// The FX color is used by the selected Render Mode.
    /// </summary>
    public SourceColor Rendercolor { get; set; } = new SourceColor(255, 255, 255);

    /// <summary>
    /// Disable Receiving Shadows
    /// </summary>
    public StartDisabled Disablereceiveshadows { get; set; } = StartDisabled.No;

    /// <summary>
    /// Render FX
    /// </summary>
    public Renderfx Renderfx { get; set; } = Renderfx.Normal;

    /// <summary>
    /// Name by which this entity is linked to another entity in a different map. When the player transitions to a new map, entities in the new map with globalnames matching entities in the previous map will have the previous map's state copied over their state.
    /// </summary>
    public string? Globalname { get; set; }

    /// <summary>
    /// Used to specify which inputs this entity will accept.
    /// </summary>
    public InputFilter InputFilter { get; set; } = InputFilter.AllowAllInputs;

    /// <summary>
    /// Start Disabled
    /// </summary>
    public StartDisabled StartDisabled { get; set; } = StartDisabled.No;

    /// <summary>
    /// Disable shadows
    /// </summary>
    public StartDisabled Disableshadows { get; set; } = StartDisabled.No;

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Ignore player +USE</summary>
    public bool IgnorePlayerUSE
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Creates a new FuncBrush</summary>
    public FuncBrush() { }

    /// <summary>Creates a new FuncBrush at the specified position</summary>
    public FuncBrush(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "_minlight", Minlight);
        WriteProperty(sb, indent, "Solidity", Solidity, Solidity.Toggle);
        WriteProperty(sb, indent, "excludednpc", Excludednpc);
        WriteProperty(sb, indent, "invert_exclusion", InvertExclusion, StartDisabled.No);
        WriteProperty(sb, indent, "solidbsp", Solidbsp, StartDisabled.No);
        WriteProperty(sb, indent, "vrad_brush_cast_shadows", VradBrushCastShadows, StartDisabled.No);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "parentname", Parentname);
        WriteProperty(sb, indent, "rendermode", Rendermode, Rendermode.Normal);
        WriteProperty(sb, indent, "renderamt", Renderamt, 255);
        WriteProperty(sb, indent, "rendercolor", Rendercolor.ToVmfString());
        WriteProperty(sb, indent, "disablereceiveshadows", Disablereceiveshadows, StartDisabled.No);
        WriteProperty(sb, indent, "renderfx", Renderfx, Renderfx.Normal);
        WriteProperty(sb, indent, "globalname", Globalname);
        WriteProperty(sb, indent, "InputFilter", InputFilter, InputFilter.AllowAllInputs);
        WriteProperty(sb, indent, "StartDisabled", StartDisabled, StartDisabled.No);
        WriteProperty(sb, indent, "disableshadows", Disableshadows, StartDisabled.No);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
