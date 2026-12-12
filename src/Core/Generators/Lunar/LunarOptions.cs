using System.Security.AccessControl;

namespace Core.Generators.Lunar;

public sealed class LunarOptions
{
    public int Width { get; init; } = 1024;
    public int Height { get; init; } = 1024;
    public int CratersCount { get; init; } = 35;
    public float CraterMinRadius { get; init; } = 12f;
    public float CraterMaxRadius { get; init; } = 63f;
    public float BackgroundDarkCraterRadiusFactor { get; init; } = 3f;
    public float BackgroundLightCraterRadiusFactor { get; init; } = 0.3f;
    public float CraterShadowOpacity { get; init; } = 0.7f; 
    public float CraterLightOpacity { get; init; } = 0.7f; 
    public float LightDegree { get; init; } = 0f;
    public int Seed { get; init; } = 0;
}