using Core.Generators.Lunar;

namespace Client.Pages.Lunar;

public sealed class LunarSettings
{
    public LunarSettings() : this(new LunarOptions())
    {
    }

    public LunarSettings(LunarOptions options)
    {
        Width = options.Width;
        Height = options.Height;
        CratersCount = options.CratersCount;
        CraterMinRadius = options.CraterMinRadius;
        CraterMaxRadius = options.CraterMaxRadius;
        LightDegree = options.LightDegree;
        Seed = options.Seed;
    }

    public int Width { get; set; }

    public int Height { get; set; }

    public int CratersCount { get; set; }

    public float CraterMinRadius { get; set; }

    public float CraterMaxRadius { get; set; }

    public float LightDegree { get; set; }

    public int Seed { get; set; }
}
