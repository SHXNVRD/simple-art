using System.Text.Json;
using System.Text.Json.Serialization;
using SkiaSharp;

namespace Client.Worker;

public sealed class SKColorJsonConverter : JsonConverter<SKColor>
{
    public override SKColor Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException("Expected a color string.");

        var value = reader.GetString();

        if (string.IsNullOrWhiteSpace(value))
            throw new JsonException("Color string is empty.");

        if (!value.StartsWith('#'))
            value = "#" + value;

        if (value.Length == 7)
        {
            return new SKColor(
                ParseByte(value.AsSpan(1, 2)),
                ParseByte(value.AsSpan(3, 2)),
                ParseByte(value.AsSpan(5, 2)));
        }

        if (value.Length == 9)
        {
            return new SKColor(
                ParseByte(value.AsSpan(3, 2)),
                ParseByte(value.AsSpan(5, 2)),
                ParseByte(value.AsSpan(7, 2)),
                ParseByte(value.AsSpan(1, 2)));
        }

        throw new JsonException($"Invalid color string '{value}'.");
    }

    public override void Write(Utf8JsonWriter writer, SKColor value, JsonSerializerOptions options)
        => writer.WriteStringValue($"#{value.Alpha:X2}{value.Red:X2}{value.Green:X2}{value.Blue:X2}");

    private static byte ParseByte(ReadOnlySpan<char> hex)
        => byte.Parse(hex, System.Globalization.NumberStyles.HexNumber);
}

public static class ArtJson
{
    public static JsonSerializerOptions Options { get; } = CreateOptions();

    public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Options);

    public static T Deserialize<T>(string json)
        => JsonSerializer.Deserialize<T>(json, Options)
           ?? throw new JsonException($"Could not deserialize {typeof(T).Name}.");

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new SKColorJsonConverter());
        return options;
    }
}
