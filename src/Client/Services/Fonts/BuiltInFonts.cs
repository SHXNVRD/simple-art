namespace Client.Services.Fonts;

public static class BuiltInFonts
{
    public static IReadOnlyList<FontAsset> All { get; } =
    [
        new(
            "inter-regular",
            "Inter Regular",
            "fonts/Inter-Regular.ttf"),

        new(
            "jetbrains-mono-regular",
            "JetBrains Mono Regular",
            "fonts/JetBrainsMono-Regular.ttf"),

        new(
            "jetbrains-mono-bold",
            "JetBrains Mono Bold",
            "fonts/JetBrainsMono-Bold.ttf"),

        new(
            "roboto-mono-regular",
            "Roboto Mono Regular",
            "fonts/RobotoMono-Regular.ttf")
    ];

    private static readonly IReadOnlyDictionary<string, FontAsset> ById = 
        All.ToDictionary(font => font.Id, StringComparer.Ordinal);

    public static FontAsset GetRequired(string id)
        => ById.TryGetValue(id, out var font) 
            ? font
            : throw new KeyNotFoundException($"Font '{id}' is not registered");
}