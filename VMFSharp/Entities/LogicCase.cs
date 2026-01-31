// Auto-generated from FGD file
using System.Numerics;
using System.Text;
using VMFSharp;

namespace VMFSharp.Entities;

/// <summary>
/// Compares an input to up to 16 preset values. If the input value is the same as  any of the preset values, an output corresponding to that value is fired.\n\n For example: if Case01 is set to 2 and Case02 is set to 5, and the input value is 5,  the OnCase02 output will be fired.\n\n This entity can also be used to select from a number of random targets via the  PickRandom input. One of the OnCase outputs that is connected to another entity will  be picked at random and fired.
/// </summary>
public partial class LogicCase : Entity
{
    /// <inheritdoc/>
    public override string ClassName => "logic_case";

    /// <summary>
    /// Case 01
    /// </summary>
    public string? Case01 { get; set; }

    /// <summary>
    /// Case 02
    /// </summary>
    public string? Case02 { get; set; }

    /// <summary>
    /// Case 03
    /// </summary>
    public string? Case03 { get; set; }

    /// <summary>
    /// Case 04
    /// </summary>
    public string? Case04 { get; set; }

    /// <summary>
    /// Case 05
    /// </summary>
    public string? Case05 { get; set; }

    /// <summary>
    /// Case 06
    /// </summary>
    public string? Case06 { get; set; }

    /// <summary>
    /// Case 07
    /// </summary>
    public string? Case07 { get; set; }

    /// <summary>
    /// Case 08
    /// </summary>
    public string? Case08 { get; set; }

    /// <summary>
    /// Case 09
    /// </summary>
    public string? Case09 { get; set; }

    /// <summary>
    /// Case 10
    /// </summary>
    public string? Case10 { get; set; }

    /// <summary>
    /// Case 11
    /// </summary>
    public string? Case11 { get; set; }

    /// <summary>
    /// Case 12
    /// </summary>
    public string? Case12 { get; set; }

    /// <summary>
    /// Case 13
    /// </summary>
    public string? Case13 { get; set; }

    /// <summary>
    /// Case 14
    /// </summary>
    public string? Case14 { get; set; }

    /// <summary>
    /// Case 15
    /// </summary>
    public string? Case15 { get; set; }

    /// <summary>
    /// Case 16
    /// </summary>
    public string? Case16 { get; set; }

    /// <summary>
    /// Name(s) of script files that are executed after all entities have spawned.
    /// </summary>
    public string? Vscripts { get; set; }

    /// <summary>
    /// Name of a function in this entity's script scope which will be called automatically.
    /// </summary>
    public string? Thinkfunction { get; set; }

    /// <summary>Creates a new LogicCase</summary>
    public LogicCase() { }

    /// <summary>Creates a new LogicCase at the specified position</summary>
    public LogicCase(Vector3 origin) : base(origin) { }

    /// <inheritdoc/>
    protected override void WriteProperties(StringBuilder sb, string indent)
    {
        base.WriteProperties(sb, indent);
        WriteProperty(sb, indent, "Case01", Case01);
        WriteProperty(sb, indent, "Case02", Case02);
        WriteProperty(sb, indent, "Case03", Case03);
        WriteProperty(sb, indent, "Case04", Case04);
        WriteProperty(sb, indent, "Case05", Case05);
        WriteProperty(sb, indent, "Case06", Case06);
        WriteProperty(sb, indent, "Case07", Case07);
        WriteProperty(sb, indent, "Case08", Case08);
        WriteProperty(sb, indent, "Case09", Case09);
        WriteProperty(sb, indent, "Case10", Case10);
        WriteProperty(sb, indent, "Case11", Case11);
        WriteProperty(sb, indent, "Case12", Case12);
        WriteProperty(sb, indent, "Case13", Case13);
        WriteProperty(sb, indent, "Case14", Case14);
        WriteProperty(sb, indent, "Case15", Case15);
        WriteProperty(sb, indent, "Case16", Case16);
        WriteProperty(sb, indent, "vscripts", Vscripts);
        WriteProperty(sb, indent, "thinkfunction", Thinkfunction);
    }
}
