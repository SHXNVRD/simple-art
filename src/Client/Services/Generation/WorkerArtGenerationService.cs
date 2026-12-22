using System.Diagnostics;
using Client.Worker;
using Client.Worker.Requests;
using Microsoft.JSInterop;

namespace Client.Services.Generation;

public sealed class WorkerArtGenerationService(IJSRuntime jsRuntime)
    : IArtGenerationService, IAsyncDisposable
{
    private const int WorkerTimeoutMs = 60_000;
    private const string WorkerAssemblyName = "Client.Worker";
    private const string GenerateMandelbrotMethod = "Client.Worker.WorkerMethods.GenerateMandelbrot";
    private const string GenerateLunarMethod = "Client.Worker.WorkerMethods.GenerateLunar";
    private const string GenerateGlyphMethod = "Client.Worker.WorkerMethods.GenerateGlyphArt";

    private readonly SemaphoreSlim _initializeLock = new(1, 1);
    private WebWorkerClient? _worker;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_worker is not null)
            return;

        await _initializeLock.WaitAsync(cancellationToken);

        try
        {
            if (_worker is null)
            {
                _worker = await WebWorkerClient.CreateAsync(
                    jsRuntime,
                    WorkerTimeoutMs,
                    WorkerAssemblyName,
                    cancellationToken);
            }
        }
        finally
        {
            _initializeLock.Release();
        }
    }

    public async Task<ArtGenerationResult> GenerateMandelbrotAsync(
        GenerateMandelbrotRequest request,
        CancellationToken cancellationToken = default)
    {
        var stopWatch = Stopwatch.StartNew();

        try
        {
            ArgumentNullException.ThrowIfNull(request);

            await InitializeAsync(cancellationToken);
            var requestJson = ArtJson.Serialize(request);

            var resultJson = await _worker!.InvokeAsync<string>(
                GenerateMandelbrotMethod,
                [requestJson],
                WorkerTimeoutMs,
                cancellationToken);

            return ArtJson.Deserialize<ArtGenerationResult>(resultJson);
        }
        finally
        {
            stopWatch.Stop();
            Console.WriteLine($"WorkerArtGenerationService.GenerateMandelbrotAsync: {stopWatch.ElapsedMilliseconds:F2} ms");
        }
    }

    public async Task<ArtGenerationResult> GenerateLunarAsync(
        GenerateLunarRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        await InitializeAsync(cancellationToken);
        var requestJson = ArtJson.Serialize(request);

        var resultJson = await _worker!.InvokeAsync<string>(
            GenerateLunarMethod,
            [requestJson],
            WorkerTimeoutMs,
            cancellationToken);

        return ArtJson.Deserialize<ArtGenerationResult>(resultJson);
    }

    public async Task<ArtGenerationResult> GenerateGlyphAsync(
        GenerateGlyphRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        await InitializeAsync(cancellationToken);
        var requestJson = ArtJson.Serialize(request);

        var resultJson = await _worker!.InvokeAsync<string>(
            GenerateGlyphMethod,
            [requestJson],
            WorkerTimeoutMs,
            cancellationToken);

        return ArtJson.Deserialize<ArtGenerationResult>(resultJson);
    }

    public async ValueTask DisposeAsync()
    {
        if (_worker is not null)
        {
            await _worker.DisposeAsync();
            _worker = null;
        }

        _initializeLock.Dispose();
    }
}
