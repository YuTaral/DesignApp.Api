using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Infrastructure.Builder;

/// <summary>
/// The room builder's common objects, read once from the embedded <c>Builder/catalog.json</c>: for each room type,
/// its most common objects with their usual sizes (centimetres) and colors, after the windows and doors every room has.
/// Each object comes in variations (shapes and sizes); the first one is the object as it is first offered. Its
/// materials are a named list of the file's <c>materials</c> (such as "upholstery"), shared by objects alike; a variation
/// made of something else names its own list. A room
/// type can borrow another's objects by key (the file's <c>borrows</c>): a laundry offers the kitchen's units,
/// the dining room's table and the living room's sofa, each written once.
/// </summary>
internal sealed class EmbeddedObjectCatalog : IObjectCatalog
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    private readonly Dictionary<RoomType, IReadOnlyList<CatalogObject>> _byRoom;

    /// <summary>Reads the catalog from this assembly.</summary>
    /// <exception cref="InvalidDataException">
    /// The catalog is missing, malformed, misses a room type, or borrows an object that isn't there or one a room already has.
    /// </exception>
    public EmbeddedObjectCatalog()
    {
        var assembly = typeof(EmbeddedObjectCatalog).Assembly;
        using var stream = assembly.GetManifestResourceStream(Constants.Builder.CatalogResource)
            ?? throw new InvalidDataException($"The resource {Constants.Builder.CatalogResource} is missing.");
        var file = JsonSerializer.Deserialize<CatalogFile>(stream, Options)
            ?? throw new InvalidDataException("The object catalog is empty.");

        _byRoom = Enum.GetValues<RoomType>().ToDictionary(
            type => type,
            type => (IReadOnlyList<CatalogObject>)file.EveryRoom
                .Concat(OwnAndBorrowed(file, type))
                .Select(o => ToObject(o, file.Materials))
                .ToList()
                .AsReadOnly());
    }

    /// <summary>A room type's objects: those it borrows from other room types first, in the file's order, then its own.</summary>
    /// <param name="file">The file.</param>
    /// <param name="type">The room type.</param>
    /// <exception cref="InvalidDataException">The room type is missing, or borrows an object that isn't there or twice.</exception>
    private static List<CatalogFileObject> OwnAndBorrowed(CatalogFile file, RoomType type)
    {
        var own = file.Rooms.TryGetValue(type, out var objects) ? objects : throw new InvalidDataException($"The catalog has no {type}.");
        var borrowed = (file.Borrows?.GetValueOrDefault(type) ?? [])
            .SelectMany(from => from.Value.Select(key => (file.Rooms.GetValueOrDefault(from.Key) ?? []).FirstOrDefault(o => o.Key == key)
                ?? throw new InvalidDataException($"The catalog's {type} borrows {key}, which {from.Key} hasn't got.")))
            .ToList();
        var all = borrowed.Concat(own).ToList();

        if (all.GroupBy(o => o.Key).FirstOrDefault(g => g.Count() > 1) is { } twice)
        {
            throw new InvalidDataException($"The catalog's {type} has {twice.Key} twice.");
        }

        return all;
    }

    /// <inheritdoc/>
    public IReadOnlyList<CatalogObject> ForRoom(RoomType roomType)
    {
        return _byRoom.GetValueOrDefault(roomType) ?? [];
    }

    /// <summary>An object of the file with its variations, the first being the object itself, and its materials.</summary>
    /// <param name="o">The object as the file stores it.</param>
    /// <param name="materials">The file's named material lists.</param>
    /// <exception cref="InvalidDataException">
    /// The object has no variations, its materials or starting material aren't in the file, or it starts with a decoration
    /// it doesn't offer.
    /// </exception>
    private static CatalogObject ToObject(CatalogFileObject o, Dictionary<string, List<string>> materials)
    {
        var made = MaterialsNamed(o.Key, o.Materials, materials);
        var material = o.Material ?? made.FirstOrDefault() ?? "";
        var variants = o.Variants
            .Select(v =>
            {
                var own = v.Materials is null ? made : MaterialsNamed(o.Key, v.Materials, materials);
                var start = v.Materials is null ? material : own.FirstOrDefault() ?? "";

                return new CatalogVariant(v.Key, v.Name, v.Label, v.Shape ?? o.Shape, v.Width, v.Depth, v.Height, v.Elevation, v.Form, v.ToCeiling, own.AsReadOnly(), start);
            })
            .ToList()
            .AsReadOnly();
        var first = variants.FirstOrDefault() ?? throw new InvalidDataException($"The catalog's {o.Key} has no variations.");

        if (material.Length > 0 && !made.Contains(material))
        {
            throw new InvalidDataException($"The catalog's {o.Key} starts in {material}, which isn't one of its materials.");
        }

        if ((o.Dressing ?? []).Except(o.Decorations ?? []).FirstOrDefault() is { } unknown)
        {
            throw new InvalidDataException($"The catalog's {o.Key} starts with {unknown}, which isn't one of its decorations.");
        }

        return new CatalogObject(o.Key, first.Label, first.Shape, first.Width, first.Depth, first.Height, HexColor.Parse(o.Color), first.Elevation, first.Form, variants,
            (o.Decorations ?? []).AsReadOnly(), first.Materials, first.Material, (o.Dressing ?? []).AsReadOnly(), o.Worktop);
    }

    /// <summary>One of the file's material lists.</summary>
    /// <param name="key">The object naming it.</param>
    /// <param name="name">The list's name; none for an object without materials.</param>
    /// <param name="materials">The file's named material lists.</param>
    /// <exception cref="InvalidDataException">The file has no list of that name.</exception>
    private static List<string> MaterialsNamed(string key, string? name, Dictionary<string, List<string>> materials)
    {
        if (name is null)
        {
            return [];
        }

        return materials.TryGetValue(name, out var list) ? list : throw new InvalidDataException($"The catalog's {key} has unknown materials {name}.");
    }

    /// <summary>The file: the objects every room has (windows and doors), and each room type's own.</summary>
    /// <param name="EveryRoom">The windows and doors.</param>
    /// <param name="Rooms">The objects of each room type.</param>
    /// <param name="Materials">The material lists objects choose from, by name (such as "upholstery").</param>
    /// <param name="Borrows">For a room type, the keys of the objects it offers from each other room type, if any.</param>
    private sealed record CatalogFile(List<CatalogFileObject> EveryRoom, Dictionary<RoomType, List<CatalogFileObject>> Rooms, Dictionary<string, List<string>> Materials,
        Dictionary<RoomType, Dictionary<RoomType, List<string>>>? Borrows = null);

    /// <summary>One object as the file stores it.</summary>
    /// <param name="Key">Its id within the room type.</param>
    /// <param name="Shape">How it is drawn (unless a variation says otherwise).</param>
    /// <param name="Color">Its color, #RRGGBB.</param>
    /// <param name="Variants">Its variations, the first being the object as first offered.</param>
    /// <param name="Decorations">The most popular small things to put on it, if any.</param>
    /// <param name="Materials">The name of its material list in the file's <c>materials</c>, if any.</param>
    /// <param name="Material">The material it starts in (the list's first when missing).</param>
    /// <param name="Dressing">The decorations it has in a furnished new room, some of <paramref name="Decorations"/>.</param>
    /// <param name="Worktop">Where a kitchen unit's worktop is, if it has one.</param>
    private sealed record CatalogFileObject(string Key, ItemShape Shape, string Color, List<CatalogFileVariant> Variants, List<string>? Decorations = null,
        string? Materials = null, string? Material = null, List<string>? Dressing = null, WorktopSpot? Worktop = null);

    /// <summary>One variation of an object as the file stores it.</summary>
    /// <param name="Key">Its id within the object.</param>
    /// <param name="Name">What the choice is called.</param>
    /// <param name="Label">The object's name in this variation.</param>
    /// <param name="Width">Its width, in centimetres.</param>
    /// <param name="Depth">Its depth, in centimetres.</param>
    /// <param name="Height">Its height, in centimetres.</param>
    /// <param name="Shape">How it is drawn, when not as the object.</param>
    /// <param name="Elevation">How high its bottom is above the floor, in centimetres (windows).</param>
    /// <param name="Form">Its outline from above.</param>
    /// <param name="ToCeiling">Whether it reaches the ceiling (a column).</param>
    /// <param name="Materials">The name of its own material list, when not made of what the object is.</param>
    private sealed record CatalogFileVariant(string Key, string Name, string Label, double Width, double Depth, double Height, ItemShape? Shape = null,
        double Elevation = 0, ItemForm Form = ItemForm.Standard, bool ToCeiling = false, string? Materials = null);
}
