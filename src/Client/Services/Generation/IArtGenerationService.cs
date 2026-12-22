using Client.Worker;
using Client.Worker.Requests;

namespace Client.Services.Generation;

public interface IArtGenerationService
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
    
    Task<ArtGenerationResult> GenerateMandelbrotAsync(
        GenerateMandelbrotRequest request, 
        CancellationToken cancellationToken = default);
    
    Task<ArtGenerationResult> GenerateLunarAsync(
        GenerateLunarRequest request, 
        CancellationToken cancellationToken = default);
    
    Task<ArtGenerationResult> GenerateGlyphAsync(
        GenerateGlyphRequest request, 
        CancellationToken cancellationToken = default);
}
