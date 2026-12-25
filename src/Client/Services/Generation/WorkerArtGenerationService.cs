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
            _worker ??= await WebWorkerClient.CreateAsync(
                jsRuntime,
                WorkerTimeoutMs,
                WorkerAssemblyName,
                cancellationToken);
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
        ArgumentNullException.ThrowIfNull(request);
        return await InvokeAsync(GenerateMandelbrotMethod, request, cancellationToken);
    }

    public Task<ArtGenerationResult> GenerateLunarAsync(
        GenerateLunarRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return InvokeAsync(GenerateLunarMethod, request, cancellationToken);
    }

    public Task<ArtGenerationResult> GenerateGlyphAsync(
        GenerateGlyphRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return InvokeAsync(GenerateGlyphMethod, request, cancellationToken);
    }

    private async Task<ArtGenerationResult> InvokeAsync<TRequest>(
        string method,
        TRequest request,
        CancellationToken cancellationToken)
    {
        await InitializeAsync(cancellationToken);

        var requestJson = ArtJson.Serialize(request);
        var resultJson = await _worker!.InvokeAsync<string>(
            method,
            [requestJson],
            WorkerTimeoutMs,
            cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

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
