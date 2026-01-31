using System.Numerics;
using System.Text;
using VMFSharp.Entities;

namespace VMFSharp;

public class Map
{
    /// <summary>Sky texture name</summary>
    public string Skyname { get; set; } = "sky_hydro_01";

    /// <summary>World brushes</summary>
    public List<Solid> Solids { get; } = new();

    /// <summary>Map entities</summary>
    public List<Entity> Entities { get; } = new();

    /// <summary>
    /// Result of a map-level carve operation.
    /// </summary>
    public readonly struct CarveResult
    {
        /// <summary>Number of original solids that were carved.</summary>
        public int SolidsCarved { get; init; }
        
        /// <summary>Number of new solids created as frame pieces.</summary>
        public int SolidsCreated { get; init; }
        
        /// <summary>The fill solids added to the carved spaces, if any (one per carved solid).</summary>
        public IReadOnlyList<Solid> FillSolids { get; init; }
        
        /// <summary>Number of fill solids created.</summary>
        public int FillCount => FillSolids?.Count ?? 0;
    }

    /// <summary>
    /// Carves a volume out of all intersecting world brushes.
    /// Useful for creating windows, doors, and other openings.
    /// </summary>
    /// <param name="volume">The volume to carve out.</param>
    /// <param name="fillMaterial">Optional material to fill the carved space (e.g., glass).</param>
    /// <returns>Result describing what was carved.</returns>
    public CarveResult Carve(AABB volume, string? fillMaterial = null)
    {
        var results = BrushCarve.SubtractFromAll(Solids, volume);
        
        if (results.Count == 0)
        {
            return new CarveResult
            {
                SolidsCarved = 0,
                SolidsCreated = 0,
                FillSolids = Array.Empty<Solid>()
            };
        }
        
        // Remove all affected originals
        foreach (var result in results)
        {
            Solids.Remove(result.Original);
        }
        
        // Add all the carved pieces
        int created = 0;
        foreach (var result in results)
        {
            foreach (var remaining in result.Remaining)
            {
                Solids.Add(remaining);
                created++;
            }
        }
        
        // Create fill brushes for each intersection (not one giant fill!)
        var fills = new List<Solid>();
        if (fillMaterial != null)
        {
            foreach (var result in results)
            {
                if (result.Intersection is AABB intersection)
                {
                    var fill = BrushCarve.CreateFill(intersection, fillMaterial);
                    Solids.Add(fill);
                    fills.Add(fill);
                }
            }
        }
        
        return new CarveResult
        {
            SolidsCarved = results.Count,
            SolidsCreated = created,
            FillSolids = fills
        };
    }

    /// <summary>
    /// Carves a box volume out of all intersecting world brushes.
    /// Convenience overload using min/max vectors.
    /// </summary>
    public CarveResult Carve(Vector3 min, Vector3 max, string? fillMaterial = null)
    {
        return Carve(new AABB(min, max), fillMaterial);
    }

    public virtual string ToVmf()
    {
        var sb = new StringBuilder();

        // World block
        sb.AppendLine("world");
        sb.AppendLine("{");
        sb.AppendLine("\t\"classname\" \"worldspawn\"");
        sb.AppendLine($"\t\"skyname\" \"{Skyname}\"");

        // World solids
        foreach (var solid in Solids)
        {
            WriteSolid(sb, solid, "\t");
        }

        sb.AppendLine("}");

        // Entities
        foreach (var entity in Entities)
        {
            sb.Append(entity.ToVmf());
        }

        return sb.ToString();
    }

    private void WriteSolid(StringBuilder sb, Solid solid, string indent)
    {
        sb.AppendLine($"{indent}solid");
        sb.AppendLine($"{indent}{{");

        foreach (var side in solid.Sides)
        {
            WriteSide(sb, side, indent + "\t");
        }

        sb.AppendLine($"{indent}}}");
    }

    private void WriteSide(StringBuilder sb, Side side, string indent)
    {
        sb.AppendLine($"{indent}side");
        sb.AppendLine($"{indent}{{");
        
        var p = side.Plane;
        sb.AppendLine($"{indent}\t\"plane\" \"({F(p.P1.X)} {F(p.P1.Y)} {F(p.P1.Z)}) ({F(p.P2.X)} {F(p.P2.Y)} {F(p.P2.Z)}) ({F(p.P3.X)} {F(p.P3.Y)} {F(p.P3.Z)})\"");
        sb.AppendLine($"{indent}\t\"material\" \"{side.Material}\"");
        sb.AppendLine($"{indent}\t\"uaxis\" \"[{F(side.UAxis.Direction.X)} {F(side.UAxis.Direction.Y)} {F(side.UAxis.Direction.Z)} {F(side.UAxis.Offset)}] {F(side.UAxis.Scale)}\"");
        sb.AppendLine($"{indent}\t\"vaxis\" \"[{F(side.VAxis.Direction.X)} {F(side.VAxis.Direction.Y)} {F(side.VAxis.Direction.Z)} {F(side.VAxis.Offset)}] {F(side.VAxis.Scale)}\"");
        
        sb.AppendLine($"{indent}}}");
    }

    // Format float, avoiding -0
    private static string F(float v) => v == 0 ? "0" : v.ToString();
}
