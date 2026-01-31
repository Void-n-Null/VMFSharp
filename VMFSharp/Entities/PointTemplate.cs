// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// Turns an entity, or set of entities, into a single template that can be instanced anywhere, and multiple times.  If there are interdependencies (entity I/O, hierarchy, or other name references) between the entities  in the template, the entities in the template will have their names changed and the interdependencies will  be reconnected to the changes names. The name change format is as follows: '&lt;original name&gt;&amp;0000', where the 0000  will be replaced with the current global template instance, so wildcard searches for '&lt;original name&gt;*' will still find them.\n If you don't want the name fixup to happen, because you're only spawning the template once, or you want inputs to  trigger all instances of the template, check the 'Preserve entity names' spawnflag. \n To spawn the template in other places, use an env_entity_maker.
/// </summary>
public partial class PointTemplate : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "point_template";

    /// <summary>
    /// Template 1
    /// </summary>
    public string? Template01 { get; set; }

    /// <summary>
    /// Template 2
    /// </summary>
    public string? Template02 { get; set; }

    /// <summary>
    /// Template 3
    /// </summary>
    public string? Template03 { get; set; }

    /// <summary>
    /// Template 4
    /// </summary>
    public string? Template04 { get; set; }

    /// <summary>
    /// Template 5
    /// </summary>
    public string? Template05 { get; set; }

    /// <summary>
    /// Template 6
    /// </summary>
    public string? Template06 { get; set; }

    /// <summary>
    /// Template 7
    /// </summary>
    public string? Template07 { get; set; }

    /// <summary>
    /// Template 8
    /// </summary>
    public string? Template08 { get; set; }

    /// <summary>
    /// Template 9
    /// </summary>
    public string? Template09 { get; set; }

    /// <summary>
    /// Template 10
    /// </summary>
    public string? Template10 { get; set; }

    /// <summary>
    /// Template 11
    /// </summary>
    public string? Template11 { get; set; }

    /// <summary>
    /// Template 12
    /// </summary>
    public string? Template12 { get; set; }

    /// <summary>
    /// Template 13
    /// </summary>
    public string? Template13 { get; set; }

    /// <summary>
    /// Template 14
    /// </summary>
    public string? Template14 { get; set; }

    /// <summary>
    /// Template 15
    /// </summary>
    public string? Template15 { get; set; }

    /// <summary>
    /// Template 16
    /// </summary>
    public string? Template16 { get; set; }

    /// <summary>
    /// Name(s) of script files that are executed after all entities have spawned.
    /// </summary>
    public string? Vscripts { get; set; }

    /// <summary>
    /// Name of a function in this entity's script scope which will be called automatically.
    /// </summary>
    public string? Thinkfunction { get; set; }

    /// <summary>Spawn flags</summary>
    public int SpawnFlags { get; set; }

    /// <summary>Don't remove template entities</summary>
    public bool DonTRemoveTemplateEntities
    {
        get => (SpawnFlags & 1) != 0;
        set => SpawnFlags = value ? SpawnFlags | 1 : SpawnFlags & ~1;
    }

    /// <summary>Preserve entity names (Don't do name fixup)</summary>
    public bool PreserveEntityNamesDonTDoNameFixup
    {
        get => (SpawnFlags & 2) != 0;
        set => SpawnFlags = value ? SpawnFlags | 2 : SpawnFlags & ~2;
    }

    /// <summary>Creates a new PointTemplate</summary>
    public PointTemplate() { }

    /// <summary>Creates a new PointTemplate at the specified position</summary>
    public PointTemplate(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "Template01", Template01);
        WriteProperty(sb, indent, "Template02", Template02);
        WriteProperty(sb, indent, "Template03", Template03);
        WriteProperty(sb, indent, "Template04", Template04);
        WriteProperty(sb, indent, "Template05", Template05);
        WriteProperty(sb, indent, "Template06", Template06);
        WriteProperty(sb, indent, "Template07", Template07);
        WriteProperty(sb, indent, "Template08", Template08);
        WriteProperty(sb, indent, "Template09", Template09);
        WriteProperty(sb, indent, "Template10", Template10);
        WriteProperty(sb, indent, "Template11", Template11);
        WriteProperty(sb, indent, "Template12", Template12);
        WriteProperty(sb, indent, "Template13", Template13);
        WriteProperty(sb, indent, "Template14", Template14);
        WriteProperty(sb, indent, "Template15", Template15);
        WriteProperty(sb, indent, "Template16", Template16);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
        if (SpawnFlags != 0)
            WriteProperty(sb, indent, "spawnflags", SpawnFlags);
    }
}
