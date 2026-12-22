namespace Client.Worker.Requests;

public sealed record GenerateLunarRequest(
    int Width,
    int Height,
    int CratersCount,
    float CraterMinRadius,
    float CraterMaxRadius,
    float LightDegree,
    int Seed);