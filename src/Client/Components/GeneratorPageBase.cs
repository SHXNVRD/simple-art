using Client.Services.Generation;
using Client.Worker;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Client.Components;

public abstract class GeneratorPageBase<TSettings> : ComponentBase, IDisposable
    where TSettings : class
{
    private CancellationTokenSource? _generationCancellation;

    [Inject]
    protected IArtGenerationService GenerationService { get; set; } = null!;

    [Inject]
    protected IJSRuntime JS { get; set; } = null!;

    protected TSettings Settings { get; set; } = null!;

    protected GeneratedImage? Image { get; private set; }

    protected bool IsGenerating { get; private set; }

    protected string? ErrorMessage { get; private set; }

    protected abstract string GeneratorName { get; }

    protected abstract TSettings CreateDefaultSettings();

    protected abstract TSettings RandomizeSettings();

    protected abstract Task<ArtGenerationResult> GenerateAsync(TSettings settings, CancellationToken cancellationToken);

    protected override void OnInitialized()
    {
        Settings = CreateDefaultSettings();
    }

    protected async Task ApplyAsync()
    {
        if (IsGenerating)
            return;

        ErrorMessage = null;
        IsGenerating = true;

        using var cancellation = new CancellationTokenSource();
        _generationCancellation = cancellation;

        try
        {
            var result = await GenerateAsync(Settings, cancellation.Token);
            cancellation.Token.ThrowIfCancellationRequested();

            Image = new GeneratedImage(
                result.ImageBase64,
                $"data:image/png;base64,{result.ImageBase64}",
                result.Width,
                result.Height);
        }
        catch (OperationCanceledException)
        {
            // Navigation or cancellation: keep the previous preview.
        }
        catch (Exception ex) when (!cancellation.IsCancellationRequested)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            if (ReferenceEquals(_generationCancellation, cancellation))
                _generationCancellation = null;

            IsGenerating = false;
        }
    }

    protected Task CancelAsync()
    {
        _generationCancellation?.Cancel();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _generationCancellation?.Cancel();
    }

    protected async Task RandomizeAsync()
    {
        if (IsGenerating)
            return;

        Settings = RandomizeSettings();
        await ApplyAsync();
    }

    protected async Task DownloadAsync()
    {
        if (Image is null)
            return;

        try
        {
            var fileName = $"{GeneratorName}-{Image.Width}x{Image.Height}.png";
            await JS.InvokeVoidAsync("simpleArt.downloadBase64", fileName, Image.Base64, "image/png");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Не удалось скачать изображение: {ex.Message}";
        }
    }
}

public sealed record GeneratedImage(
    string Base64,
    string DataUrl,
    int Width,
    int Height);
