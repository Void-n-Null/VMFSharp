using System.Collections.Generic;

namespace VMFSharp;

public sealed class Map
{
    public WorldConfiguration World { get; } = new();

    public string ToVmf()
    {
        return "asdf";
    }
}

public sealed class WorldConfiguration
{
    public List<Solid> Solids { get; } = new();
    public Dictionary<string, string> Properties { get; } = new();
}
