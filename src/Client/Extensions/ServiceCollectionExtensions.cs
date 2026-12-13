using Client.Services.Fonts;
using Core.Abstractions;
using Core.Generators.Fractals;
using Core.Generators.Glyph;
using Core.Generators.Lunar;
using Core.Generators.Mandelbrot;
using Core.Shared;

namespace Client.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddArtGenerators(this IServiceCollection services)
    {
        services
            .AddScoped<ISkiaTypefaceProvider, SkiaTypefaceProvider>()
            .AddScoped<IArtGenerator<GlyphOptions>, GlyphGenerator>()
            .AddScoped<IArtGenerator<LunarOptions>, LunarGenerator>()
            .AddScoped<IArtGenerator<MandelbrotOptions>, MandelbrotGenerator>();

        return services;
    }
}