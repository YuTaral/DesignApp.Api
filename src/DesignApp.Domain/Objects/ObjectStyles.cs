using System.Collections.Frozen;
using System.Reflection;
using System.Text.Json;

namespace DesignApp.Domain.Objects;

/// <summary>
/// The catalog's object styles, read from <c>Data/object-styles.json</c>: the design styles (Modern, Scandinavian...),
/// whose words go before an object's name ("scandinavian sofa"), and the pieces' own styles (a sofa's arms, a vanity's
/// front...), whose words go after it ("sofa with track arms, divided cushions"). The construction styles (from the
/// fitted kitchen's fronts on) are piece styles whose build the photo prompt also asks the image model to keep. A piece
/// style may word itself differently for some catalog objects, by their label. Adding a style is one entry in that file (and its 3D model
/// and name in the web app); the code names only the styles it treats specially (<see cref="Constants.Styles"/>).
/// </summary>
public static class ObjectStyles
{
    /// <summary>Each style by its name (any letter case), with its words.</summary>
    private static readonly FrozenDictionary<string, StyleWords> All = Read();

    /// <summary>Every style's name, design styles first, as the file lists them.</summary>
    public static IReadOnlyList<string> Names { get; } = [.. All.Values.OrderBy(style => style.Order).Select(style => style.Name)];

    /// <summary>A style's name as the catalog spells it.</summary>
    /// <param name="name">The name in any letter case.</param>
    /// <returns>The name, or <c>null</c> when there is no such style.</returns>
    public static string? Find(string? name)
    {
        return name is not null && All.TryGetValue(name.Trim(), out var style) ? style.Name : null;
    }

    /// <summary>Whether a style is a design style (its words go before the object's name).</summary>
    /// <param name="name">A style's name.</param>
    public static bool IsDesignStyle(string name)
    {
        return All.TryGetValue(name, out var style) && style.Design;
    }

    /// <summary>Whether a style is a construction style (the photo prompt asks to keep its build).</summary>
    /// <param name="name">A style's name.</param>
    public static bool KeepsConstruction(string name)
    {
        return All.TryGetValue(name, out var style) && style.Construction;
    }

    /// <summary>The words that describe a style on an object, such as "track arms, divided cushions".</summary>
    /// <param name="name">The style's name.</param>
    /// <param name="label">The object's label, for the styles worded differently on some objects.</param>
    /// <exception cref="KeyNotFoundException">There is no such style.</exception>
    public static string Words(string name, string label)
    {
        var style = All[name];

        return style.ByLabel?.GetValueOrDefault(label) ?? style.Words;
    }

    /// <summary>Reads the styles from the embedded file.</summary>
    /// <exception cref="InvalidOperationException">The file is missing or a style is listed twice.</exception>
    private static FrozenDictionary<string, StyleWords> Read()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(Constants.Styles.Resource)
            ?? throw new InvalidOperationException(Constants.Styles.Missing);
        using var json = JsonDocument.Parse(stream);
        var styles = new Dictionary<string, StyleWords>(StringComparer.OrdinalIgnoreCase);
        var order = 0;

        var groups = new[] { (Constants.Styles.DesignGroup, true, false), (Constants.Styles.PieceGroup, false, false), (Constants.Styles.ConstructionGroup, false, true) };

        foreach (var (group, design, construction) in groups)
        {
            foreach (var entry in json.RootElement.GetProperty(group).EnumerateObject())
            {
                var style = entry.Value.ValueKind == JsonValueKind.String
                    ? new StyleWords(entry.Name, entry.Value.GetString()!, null, design, construction, order++)
                    : new StyleWords(entry.Name, entry.Value.GetProperty(Constants.Styles.WordsField).GetString()!,
                        entry.Value.GetProperty(Constants.Styles.ByLabelField).EnumerateObject().ToFrozenDictionary(l => l.Name, l => l.Value.GetString()!),
                        design, construction, order++);

                if (!styles.TryAdd(entry.Name, style))
                {
                    throw new InvalidOperationException(Constants.Styles.Twice(entry.Name));
                }
            }
        }

        return styles.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>One style.</summary>
    /// <param name="Name">Its name as the catalog spells it.</param>
    /// <param name="Words">The words that describe it.</param>
    /// <param name="ByLabel">Its own words on some objects, by their label; <c>null</c> when it has none.</param>
    /// <param name="Design">Whether it is a design style.</param>
    /// <param name="Construction">Whether it is a construction style.</param>
    /// <param name="Order">Its place in the file.</param>
    private sealed record StyleWords(string Name, string Words, FrozenDictionary<string, string>? ByLabel, bool Design, bool Construction, int Order);
}
