using SkiaSharp;

namespace Core.Abstractions;

public interface IArtGenerator<in TOptions>
{
    void Draw(
        SKCanvas canvas,
        TOptions options,
        GenerationContext context);
}