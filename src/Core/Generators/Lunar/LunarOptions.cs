namespace Core.Generators.Lunar;

public sealed record LunarOptions
{
    public int Width { get; init; } = 1024;
    public int Height { get; init; } = 1024;
    public int CratersCount { get; init; } = 35;
    public float CraterMinRadius { get; init; } = 12f;
    public float CraterMaxRadius { get; init; } = 63f;
    public float LightDegree { get; init; } = 0f;
    public int Seed { get; init; } = 0;
}
