using System.Text.Json;
using System.Text.Json.Serialization;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>A product's editable finish in a suggested room. Manual additions retain their catalog defaults.</summary>
internal sealed record StarterFinish(string Style, string Color, string? Material, string[]? Decorations)
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
    private static readonly Dictionary<RoomType, Dictionary<string, StarterFinish>> Rooms = Read();

    internal static IReadOnlyDictionary<string, StarterFinish> For(RoomType type)
    {
        return Rooms[type];
    }

    private static Dictionary<RoomType, Dictionary<string, StarterFinish>> Read()
    {
        using var stream = typeof(StarterFinish).Assembly.GetManifestResourceStream("DesignApp.Application.Data.starter-finishes.json")
            ?? throw new InvalidDataException("Missing starter finishes.");

        return JsonSerializer.Deserialize<Dictionary<RoomType, Dictionary<string, StarterFinish>>>(stream, Options)
            ?? throw new InvalidDataException("Empty starter finishes.");
    }
}
