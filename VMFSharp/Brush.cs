using System.Numerics;

namespace VMFSharp;

public class Brush
{
    public Solid Solid { get; }

    private Brush(Solid solid) => Solid = solid;

    public static Brush CreateBox(Vector3 min, Vector3 max, string material = "DEV/DEV_MEASUREGENERIC01")
    {
        var solid = new Solid();

        // Top face (Z+)
        solid.Sides.Add(new Side
        {
            Plane = new Plane(
                new Vector3(min.X, max.Y, max.Z),
                new Vector3(max.X, max.Y, max.Z),
                new Vector3(max.X, min.Y, max.Z)
            ),
            Material = material,
            UAxis = new UVAxis(Vector3.UnitX, 0, 0.25f),
            VAxis = new UVAxis(-Vector3.UnitY, 0, 0.25f)
        });

        // Bottom face (Z-)
        solid.Sides.Add(new Side
        {
            Plane = new Plane(
                new Vector3(min.X, min.Y, min.Z),
                new Vector3(max.X, min.Y, min.Z),
                new Vector3(max.X, max.Y, min.Z)
            ),
            Material = material,
            UAxis = new UVAxis(Vector3.UnitX, 0, 0.25f),
            VAxis = new UVAxis(-Vector3.UnitY, 0, 0.25f)
        });

        // Left face (X-)
        solid.Sides.Add(new Side
        {
            Plane = new Plane(
                new Vector3(min.X, max.Y, max.Z),
                new Vector3(min.X, min.Y, max.Z),
                new Vector3(min.X, min.Y, min.Z)
            ),
            Material = material,
            UAxis = new UVAxis(Vector3.UnitY, 0, 0.25f),
            VAxis = new UVAxis(-Vector3.UnitZ, 0, 0.25f)
        });

        // Right face (X+)
        solid.Sides.Add(new Side
        {
            Plane = new Plane(
                new Vector3(max.X, max.Y, min.Z),
                new Vector3(max.X, min.Y, min.Z),
                new Vector3(max.X, min.Y, max.Z)
            ),
            Material = material,
            UAxis = new UVAxis(Vector3.UnitY, 0, 0.25f),
            VAxis = new UVAxis(-Vector3.UnitZ, 0, 0.25f)
        });

        // Front face (Y+)
        solid.Sides.Add(new Side
        {
            Plane = new Plane(
                new Vector3(max.X, max.Y, max.Z),
                new Vector3(min.X, max.Y, max.Z),
                new Vector3(min.X, max.Y, min.Z)
            ),
            Material = material,
            UAxis = new UVAxis(Vector3.UnitX, 0, 0.25f),
            VAxis = new UVAxis(-Vector3.UnitZ, 0, 0.25f)
        });

        // Back face (Y-)
        solid.Sides.Add(new Side
        {
            Plane = new Plane(
                new Vector3(max.X, min.Y, min.Z),
                new Vector3(min.X, min.Y, min.Z),
                new Vector3(min.X, min.Y, max.Z)
            ),
            Material = material,
            UAxis = new UVAxis(Vector3.UnitX, 0, 0.25f),
            VAxis = new UVAxis(-Vector3.UnitZ, 0, 0.25f)
        });

        return new Brush(solid);
    }

    public static implicit operator Solid(Brush brush) => brush.Solid;
}
