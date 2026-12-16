using SkiaSharp;

namespace Core.Coloring;


public sealed record ColorPalette(string Id, IReadOnlyList<SKColor> Colors);