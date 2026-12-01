using System.Text.RegularExpressions;

using P = DesignApp.Application.Constants.Builder.Prompt;

namespace DesignApp.Application.Helpers;

/// <summary>
/// An object's name as the photo prompt gives it. A name that says another material than the object's own ("black mesh
/// office chair" made of cognac leather) loses that material and the color words right before it, since the prompt puts
/// the object's own color and material in front of its name: "cognac leather office chair with armrests". Only the name's
/// head counts (before "with", "and" or a comma); a material joined to the next word ("glass-front") or a part's material
/// (glass, a shade) describes a part and stays. A name that also says the object's material ("leather" for cognac leather,
/// "oak" for oak veneer) is left as it is.
/// </summary>
public static class NameMaterials
{
    private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
    private static readonly Regex Materials = new(
        $@"(?<![\p{{L}}\p{{N}}])(?:{string.Join('|', P.NameMaterials.OrderByDescending(m => m.Length).Select(Regex.Escape))})(?![\p{{L}}\p{{N}}]|-\p{{L}})", Options);
    private static readonly Regex Colors = new($@"(?:^|(?<=\s))(?:(?:{string.Join('|', P.NameColorWords.Select(Regex.Escape))})[\s-]+)+$", Options);
    private static readonly Regex HeadEnd = new(P.NameHeadEnd, Options);

    /// <summary>The object's name without a material it isn't made of.</summary>
    /// <param name="label">Its name.</param>
    /// <param name="material">What it is made of; empty or null for none.</param>
    /// <returns>The name, the same when it says no other material.</returns>
    public static string Fitted(string label, string? material)
    {
        var own = material?.Trim() ?? "";

        if (own.Length == 0)
        {
            return label;
        }

        var end = HeadEnd.Match(label);
        var head = end.Success ? label[..end.Index] : label;
        var found = Materials.Matches(head).Where(m => !P.PartMaterials.Contains(m.Value, StringComparer.OrdinalIgnoreCase)).ToList();

        if (found.Count == 0 || found.Exists(m => Fits(m.Value, own)))
        {
            return label;
        }

        var said = found[0];
        var color = Colors.Match(label[..said.Index]);
        var start = color.Success ? color.Index : said.Index;
        var fitted = (label[..start] + label[(said.Index + said.Length)..].TrimStart()).Trim();

        return fitted.Length == 0 ? label : fitted;
    }

    /// <summary>Whether a material a name says fits the object's: one is the other or part of it, word for word.</summary>
    /// <param name="said">The material the name says.</param>
    /// <param name="own">The object's material.</param>
    private static bool Fits(string said, string own)
    {
        return Word(said).IsMatch(own) || Word(own).IsMatch(said);
    }

    /// <summary>A pattern for a word or words standing on their own, in any case.</summary>
    /// <param name="words">The word or words.</param>
    private static Regex Word(string words)
    {
        return new Regex($@"(?<![\p{{L}}\p{{N}}]){Regex.Escape(words)}(?![\p{{L}}\p{{N}}])", Options);
    }
}
