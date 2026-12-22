using SkiaSharp;

namespace Client.Worker.Requests;

public sealed record GenerateMandelbrotRequest(
    int Width,
    int Height,
    int MaxIterations,
    double Zoom,
    double CenterX,
    double CenterY,
    int ColorCycles,
    IReadOnlyList<SKColor> Colors);