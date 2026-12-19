using System.Text.RegularExpressions;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Objects;
using static DesignApp.Domain.Constants;
using B = DesignApp.Application.Constants.Builder.Prompt;
using P = DesignApp.Application.Constants.Panoramas.Prompt;
using S = DesignApp.Application.Constants.Sphere;

namespace DesignApp.Application.Helpers;

/// <summary>One consistent description for both the panorama prompt and its numbered layout boxes.</summary>
internal static partial class AutomaticSphere
{
    /// <summary>Preserve the first still's styling when present. A standalone panorama uses the measured inventory.</summary>
    internal static string Flare(RoomPlan guide, PanoramaRequest request, PhotoPalette palette, bool temporary, bool referenced)
    {
        if (!referenced)
        {
            return S.Projection + Write(guide, request, palette, temporary, false);
        }

        var extra = string.IsNullOrWhiteSpace(request.Instructions) ? "" : B.Extra(request.Instructions.Trim());
        return $"{S.Projection}{S.Appearance}Style {request.Style}, {PlanPrompt.RoomWords(guide.RoomType)}. " +
            $"Palette {palette.Fabric.Value}, {palette.Cabinet.Value}, {palette.Accent.Value}, {palette.Detail.Value}. {extra}";
    }

    internal static string Write(RoomPlan guide, PanoramaRequest request, PhotoPalette palette, bool temporary, bool referenced)
    {
        var style = request.Style;
        var light = guide.RoomType == RoomType.Kitchen ? S.Kitchen(style).Light : guide.Finish.TimeOfDay;
        var objects = guide.Items.Select((item, index) =>
            $"{index + 1}. {Describe(item, style, palette, temporary, guide.RoomType)}{P.Wide(PlanPrompt.Cm(item.Width))}{B.ItemNote(item.PhotoInstructions)}");
        var dimensions = P.Room(PlanPrompt.Cm(guide.Width * 100), PlanPrompt.Cm(guide.Length * 100), PlanPrompt.Cm(guide.Height * 100));
        var extra = string.IsNullOrWhiteSpace(request.Instructions) ? "" : B.Extra(request.Instructions.Trim());
        var reference = referenced ? S.Reference : "";

        return $"{P.Intro(PlanPrompt.RoomWords(guide.RoomType))}{reference} The style is {style}. {dimensions} " +
            $"Walls {guide.WallColor.Value}, {guide.FloorType} floor {guide.FloorColor.Value}. Time of day {light}. " +
            $"Palette {palette.Fabric.Value}, {palette.Cabinet.Value}, {palette.Accent.Value}, {palette.Detail.Value}. " +
            $"{extra} {S.Contents} {P.Objects(string.Join("; ", objects))}";
    }

    /// <summary>Generated layouts carry suggested accessories. Only saved choices belong in the photograph.</summary>
    internal static string Describe(PlanItem item, PhotoStyle style, PhotoPalette palette, bool temporary, RoomType room)
    {
        var kitchen = room == RoomType.Kitchen && item.ProductId is null;
        var color = kitchen && item.Worktop is not null ? palette.Fabric
            : kitchen && item.Shape == ItemShape.PendantLight ? palette.Accent : item.Color;
        var finish = $"{PlanPrompt.Color(color)} {item.Material}";
        var name = S.Storage.GetValueOrDefault(item.Label, item.Label);
        var title = item.Shape == ItemShape.Picture ? B.Framed(name, finish) : $"{finish} {name}";

        if (item.Covering is { } c)
        {
            title += B.Covered(c.Kind, c.Fabric + " ", PlanPrompt.Color(c.Color), B.LengthWords(c.Length), c.Style);
        }

        if (item.Worktop is { } top)
        {
            var material = kitchen ? S.Kitchen(style).Material : top.Material;
            var surface = kitchen ? palette.Cabinet : top.Color;

            title += $", {material} worktop {surface.Value}" + (top.Backsplash == BacksplashKind.Upstand ? " with matching upstand" : "");
        }

        if (item.Form != ItemForm.Standard || item.Style is not null)
        {
            title += $", {item.Form} {item.Style}";
        }

        if (!temporary && item.Decorations.Names.Count > 0)
        {
            return title + " with only " + string.Join(", ", item.Decorations.Names);
        }

        return title + EmptySurface(item) + S.Bare;
    }

    private static string EmptySurface(PlanItem item)
    {
        if (S.Storage.ContainsKey(item.Label))
        {
            return item.Label.Equals(S.Shelf, StringComparison.OrdinalIgnoreCase) ? S.EmptyShelf : S.EmptyStorage;
        }

        if (item.Worktop is not null || Counters().IsMatch(item.Label))
        {
            return S.EmptyCounter;
        }

        return Tables().IsMatch(item.Label) && !Fixtures().IsMatch(item.Label) ? S.EmptyTable : "";
    }

    [GeneratedRegex(S.Counters, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Counters();

    [GeneratedRegex(S.Tables, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Tables();

    [GeneratedRegex(S.Fixtures, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Fixtures();
}
