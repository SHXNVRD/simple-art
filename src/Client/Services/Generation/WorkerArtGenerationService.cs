using Client.Worker;
using Client.Worker.Requests;
using Microsoft.JSInterop;

namespace Client.Services.Generation;

public sealed class WorkerArtGenerationService(IJSRuntime jsRuntime, HttpClient httpClient) 
    : IArtGenerationService, IAsyncDisposable
{
    private const int WorkerTimeoutMs = 60_000;
    private const string WorkerAssemblyName = "Client.Worker";
    private const string GenerateMandelbrotMethod = "Client.Worker.WorkerMethods.GenerateMandelbrot";
    private const string GenerateLunarMethod = "Client.Worker.WorkerMethods.GenerateLunar";
    private const string GenerateGlyphMethod = "Client.Worker.WorkerMethods.GenerateGlyph";

    private WebWorkerClient? _worker;
    private bool _isInitialized;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (!_isInitialized)
        {
            _worker ??= await WebWorkerClient.CreateAsync(
                jsRuntime,
                WorkerTimeoutMs,
                WorkerAssemblyName,
                cancellationToken);
            
            _isInitialized = true;
        }
    }

    public async Task<ArtGenerationResult> GenerateMandelbrotAsync(GenerateMandelbrotRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var requestJson = ArtJson.Serialize(request);

        var result = await _worker!.InvokeAsync<string>(GenerateMandelbrotMethod, [requestJson], cancellationToken: cancellationToken);
        return ArtJson.Deserialize<ArtGenerationResult>(result);
    }

    public async Task<ArtGenerationResult> GenerateLunarAsync(GenerateLunarRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var requestJson = ArtJson.Serialize(request);

        var result = await _worker!.InvokeAsync<string>(GenerateLunarMethod, [requestJson], cancellationToken: cancellationToken);
        return ArtJson.Deserialize<ArtGenerationResult>(result);
    }

    public async Task<ArtGenerationResult> GenerateGlyphAsync(GenerateGlyphRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var requestJson = ArtJson.Serialize(request);

        var result = await _worker!.InvokeAsync<string>(GenerateGlyphMethod, [requestJson], cancellationToken: cancellationToken);
        return ArtJson.Deserialize<ArtGenerationResult>(result);
    }
    
    public async ValueTask DisposeAsync()
    {
        if (_worker is not null)
        {
            await _worker.DisposeAsync();
            _worker = null;
        }
    }
}
