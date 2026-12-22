using Client.Services.Generation;

namespace Client.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddArtGenerators(this IServiceCollection services)
    {
        services.AddScoped<IArtGenerationService, WorkerArtGenerationService>();

        return services;
    }
}
