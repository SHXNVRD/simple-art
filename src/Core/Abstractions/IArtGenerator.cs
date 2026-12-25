using SkiaSharp;

namespace Core.Abstractions;

public interface IArtGenerator<in TOptions>
{
    Task DrawAsync(
        SKCanvas canvas,
        TOptions options,
        GenerationContext context);
}
