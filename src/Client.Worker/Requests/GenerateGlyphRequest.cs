using Core.Generators.Glyph;
using SkiaSharp;

namespace Client.Worker.Requests;

public sealed record GenerateGlyphRequest(
    int Width,
    int Height,
    float FontSize,
    string FontName,
    IReadOnlyCollection<SKColor> Foregrounds,
    SKColor Background,
    IReadOnlyList<char> Glyphs,
    int MaxVirtualGlyphsAbove,
    float ForegroundMinOpacity,
    int MinSectionLength,
    int MaxSectionLength,
    GlyphColorSelection GlyphColorSelection,
    int Seed);