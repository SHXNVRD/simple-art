namespace Client.Worker;

public sealed record ArtGenerationResult(
    string ImageBase64,
    int Width,
    int Height);
