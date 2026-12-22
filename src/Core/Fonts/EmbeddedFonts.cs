namespace Core.Fonts;

public static class EmbeddedFonts
{
    private static readonly Dictionary<string, string> All =
        new()
        {
            ["Inter Regular"] = "Core.Assets.Fonts.inter-Regular.ttf",
            ["JetBrains Mono Regular"] = "Core.Assets.Fonts.JetBrainsMono-Regular.ttf",
            ["JetBrains Mono Bold"] = "Core.Assets.Fonts.JetBrainsMono-Bold.ttf",
            ["Roboto Mono Regular"] = "Core.Assets.Fonts.RobotoMono-Regular.ttf",
        };

    public static string DefaultFontName => "JetBrains Mono Regular";
    
    public static string[] FontsNames => [..All.Keys];
    
    public static string GetRequired(string name)
        => All.TryGetValue(name, out var font)
            ? font
            : throw new KeyNotFoundException($"Font '{name}' is not registered");
}