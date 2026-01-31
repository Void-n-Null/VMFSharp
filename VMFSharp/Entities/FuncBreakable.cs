// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// A brush entity that can be broken from damage, or an input.
/// </summary>
public partial class FuncBreakable : BrushEntity
{
    /// <inheritdoc/>
    public override string ClassName => "func_breakable";

    /// <summary>
    /// The prop will ignore any damage events if the damage is less than this amount.
    /// </summary>
    public int Minhealthdmg { get; set; } = 0;

    /// <summary>
    /// The minimum level of ambient light that hits this brush.
    /// </summary>
    public string? Minlight { get; set; }

    /// <summary>
    /// Scales damage energy when this object is hit by a physics object. NOTE: 0 means this feature is disabled for backwards compatibility.\nSet to 1.0 for materials as strong as flesh, smaller numbers indicate stronger materials.
    /// </summary>
    public float Physdamagescale { get; set; } = 1.0f;

    /// <summary>
    /// Set to the best approximation of the size and material of this entity's brushes. If set, it will override this entity's health and damage taken from various weapons. See the propdata.txt file in the scripts directory of your MOD to get a detailed list of what each entry specifies.
    /// </summary>
    public Propdata Propdata { get; set; } = Propdata.None;

    /// <summary>
    /// Number of points of damage to take before breaking. 0 means don't break.
    /// </summary>
    public int Health { get; set; } = 1;

    /// <summary>
    /// Set to the material type of the brush. Used to decide what sounds to make when damaged, and what gibs to produce when broken.
    /// </summary>
    public Material Material { get; set; } = Material.Glass;

    /// <summary>
    /// Used to decide which direction to throw gibs when broken.
    /// </summary>
    public Explosion Explosion { get; set; } = Explosion.Random;

    /// <summary>
    /// Specifies the direction to throw gibs when this breakable breaks. Be sure to select Use Precise Gib Dir in the Gibs Direction field!
    /// </summary>
    public string? Gibdir { get; set; } = "0 0 0";

    /// <summary>
    /// Used to determine whether or not damage should cause the brush to move.
    /// </summary>
    public StartDisabled Nodamageforces { get; set; } = StartDisabled.No;

    /// <summary>
    /// Used by HL1Port to specify a custom gib model to break into, overriding the 'Material Type'.
    /// </summary>
    public string? Gibmodel { get; set; }

    /// <summary>
    /// When broken, an entity of the selected type will be created.
    /// </summary>
    public Spawnobject Spawnobject { get; set; } = Spawnobject.Item_Battery;

    /// <summary>
    /// If non-zero, when this entity breaks it will create an explosion that causes the specified amount of damage.
    /// </summary>
    public int Explodemagnitude { get; set; } = 0;

    /// <summary>
    /// Delay, in seconds, after 'broken' by pressure before breaking apart (allows for sound to play before breaking apart).
    /// </summary>
    public float Pressuredelay { get; set; } = 0f;

    /// <summary>
    /// If non-zero, when this entity breaks it will create an explosion that causes the specified amount of damage. See also 'Explosion Radius'.
    /// </summary>
    public float ExplodeDamage { get; set; } = 0f;

    /// <summary>
    /// If non-zero, when this entity breaks it will create an explosion with a radius of the specified amount. See also 'Explosion Damage'.
    /// </summary>
    public float ExplodeRadius { get; set; } = 0f;

    /// <summary>
    /// Used to limit the amount of gibs produced when this entity breaks, for performance reasons.
    /// </summary>
    public PerformanceMode PerformanceMode { get; set; } = PerformanceMode.Normal;

    /// <summary>
    /// If set, will use this break model message instead of the normal break behavior.
    /// </summary>
    public string? BreakModelMessage { get; set; }

    /// <summary>
    /// Name(s) of script files that are executed after all entities have spawned.
    /// </summary>
    public string? Vscripts { get; set; }

    /// <summary>
    /// Name of a function in this entity's script scope which will be called automatically.
    /// </summary>
    public string? Thinkfunction { get; set; }

    /// <summary>
    /// Name of the filter entity that controls which entities can damage us.
    /// </summary>
    public string? Damagefilter { get; set; }

    /// <summary>
    /// Disable shadows
    /// </summary>
    public StartDisabled Disableshadows { get; set; } = StartDisabled.No;

    /// <summary>
    /// The name of this entity's parent in the movement hierarchy. Entities with parents move with their parent.
    /// </summary>
    public string? Parentname { get; set; }

    /// <summary>
    /// Name by which this entity is linked to another entity in a different map. When the player transitions to a new map, entities in the new map with globalnames matching entities in the previous map will have the previous map's state copied over their state.
    /// </summary>
    public string? Globalname { get; set; }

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

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Only Break on Trigger</summary>
    public bool OnlyBreakOnTrigger
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Break on Touch</summary>
    public bool BreakOnTouch
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Break on Pressure</summary>
    public bool BreakOnPressure
    {
        get => (SpawnFlags & 4) != 0;
        set => SpawnFlags = value ? SpawnFlags | 4 : SpawnFlags & ~4;
    }

    /// <summary>Break immediately on Physics</summary>
    public bool BreakImmediatelyOnPhysics
    {
        get => (SpawnFlags & 512) != 0;
        set => SpawnFlags = value ? SpawnFlags | 512 : SpawnFlags & ~512;
    }

    /// <summary>Don't take physics damage</summary>
    public bool DonTTakePhysicsDamage
    {
        get => (SpawnFlags & 1024) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1024 : SpawnFlags & ~1024;
    }

    /// <summary>Don't allow bullet penetration</summary>
    public bool DonTAllowBulletPenetration
    {
        get => (SpawnFlags & 2048) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2048 : SpawnFlags & ~2048;
    }

    /// <summary>Creates a new FuncBreakable</summary>
    public FuncBreakable() { }

    /// <summary>Creates a new FuncBreakable at the specified position</summary>
    public FuncBreakable(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "minhealthdmg", Minhealthdmg, 0);
        WriteProperty(sb, indent, "_minlight", Minlight);
        WriteProperty(sb, indent, "physdamagescale", Physdamagescale, 1.0f);
        WriteProperty(sb, indent, "propdata", Propdata, Propdata.None);
        WriteProperty(sb, indent, "health", Health, 1);
        WriteProperty(sb, indent, "material", Material, Material.Glass);
        WriteProperty(sb, indent, "explosion", Explosion, Explosion.Random);
        WriteProperty(sb, indent, "gibdir", Gibdir);
        WriteProperty(sb, indent, "nodamageforces", Nodamageforces, StartDisabled.No);
        WriteProperty(sb, indent, "gibmodel", Gibmodel);
        WriteProperty(sb, indent, "spawnobject", Spawnobject, Spawnobject.Item_Battery);
        WriteProperty(sb, indent, "explodemagnitude", Explodemagnitude, 0);
        WriteProperty(sb, indent, "pressuredelay", Pressuredelay, 0f);
        WriteProperty(sb, indent, "ExplodeDamage", ExplodeDamage, 0f);
        WriteProperty(sb, indent, "ExplodeRadius", ExplodeRadius, 0f);
        WriteProperty(sb, indent, "PerformanceMode", PerformanceMode, PerformanceMode.Normal);
        WriteProperty(sb, indent, "BreakModelMessage", BreakModelMessage);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        WriteProperty(sb, indent, "damagefilter", Damagefilter);
        WriteProperty(sb, indent, "disableshadows", Disableshadows, StartDisabled.No);
        WriteProperty(sb, indent, "parentname", Parentname);
        WriteProperty(sb, indent, "globalname", Globalname);
        WriteProperty(sb, indent, "rendermode", Rendermode, Rendermode.Normal);
        WriteProperty(sb, indent, "renderamt", Renderamt, 255);
        WriteProperty(sb, indent, "rendercolor", Rendercolor.ToVmfString());
        WriteProperty(sb, indent, "disablereceiveshadows", Disablereceiveshadows, StartDisabled.No);
        WriteProperty(sb, indent, "renderfx", Renderfx, Renderfx.Normal);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
