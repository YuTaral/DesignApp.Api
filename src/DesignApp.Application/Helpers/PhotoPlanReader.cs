using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Extensions;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

using SL = DesignApp.Application.Constants.Builder.Layout;

namespace DesignApp.Application.Helpers;

/// <summary>
/// Turns a photo plan as the AI read it into what a room plan takes: sizes kept to a plan's range (centimetres read as
/// metres), the camera's spot kept inside the room, each object made from its catalog object and checked, then tidied
/// by <see cref="PhotoLayout"/>, which keeps the camera's spot clear.
/// </summary>
public static class PhotoPlanReader
{
    /// <summary>The objects a photo plan may use: every room type's, each once.</summary>
    /// <param name="catalog">The catalog.</param>
    public static IReadOnlyList<CatalogObject> Offered(IObjectCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        return [.. Enum.GetValues<RoomType>().SelectMany(catalog.ForRoom).DistinctBy(o => o.Key)];
    }

    /// <summary>The photo plan made ready for a room plan.</summary>
    /// <param name="answer">The plan as the AI read it.</param>
    /// <param name="offered">The objects it could use (see <see cref="Offered"/>).</param>
    public static TidiedPhotoPlan Read(PhotoPlan answer, IReadOnlyList<CatalogObject> offered)
    {
        ArgumentNullException.ThrowIfNull(answer);
        ArgumentNullException.ThrowIfNull(offered);
        var plain = RoomFinish.Default;
        var (width, length, height) = (Metres(answer.Width, Plans.MinWallMetres, Plans.MaxWallMetres), Metres(answer.Length, Plans.MinWallMetres, Plans.MaxWallMetres),
            Metres(answer.Height, Plans.MinHeightMetres, Plans.MaxHeightMetres));
        var byKey = offered.ToDictionary(o => o.Key);
        var leftOut = new List<string>();
        var items = answer.Objects.Select(o => ToItem(o, byKey, width * 100, length * 100, answer.Worktop, leftOut)).OfType<PlanItem>().ToList();
        var inset = Constants.Builder.Camera.Inset;
        var camera = new OutlinePoint(Math.Round(Inside(answer.Camera.X, inset, width * 100 - inset)), Math.Round(Inside(answer.Camera.Y, inset, length * 100 - inset)));
        var (tidied, unplaced) = PhotoLayout.Tidy(width, length, height, items, camera);
        var wallColor = HexColor.TryParse(answer.WallColor, out var walls) ? walls : HexColor.Parse(Plans.DefaultWallColor);
        var floorColor = HexColor.TryParse(answer.FloorColor, out var floor) ? floor : HexColor.Parse(Plans.DefaultFloorColor);
        var finish = answer.Finish is { } read ? FinishFrom(answer, read) : new RoomFinish(answer.Walls, [], plain.CeilingColor, plain.TrimColor, plain.TimeOfDay);
        // The ceiling light the photo shows, in the room's middle (spotlights spread over it); it takes no floor, so it isn't tidied.
        var light = SL.CeilingLightKeys.TryGetValue(answer.CeilingLight, out var key) && byKey.TryGetValue(key, out var lamp)
            ? LayoutRoom.LightFrom(lamp, width * 50, length * 50, height * 100,
                lamp.Shape is ItemShape.Spotlight ? width * 100 - 2 * SL.SpotInset : null, lamp.Shape is ItemShape.Spotlight ? length * 100 - 2 * SL.SpotInset : null)
            : null;
        List<PlanItem> lights = light is null ? [] : [light];

        return new TidiedPhotoPlan(width, length, height, wallColor, floorColor, finish, camera, [.. tidied.Take(Plans.MaxItems - lights.Count), .. lights], [.. leftOut, .. unplaced]);
    }

    /// <summary>
    /// The room's finish as the photo shows it, each part checked: a color that isn't #RRGGBB, a choice that isn't one of
    /// the builder's, or a floor material that isn't one of its floor type's keeps the plain room's.
    /// </summary>
    /// <param name="answer">The plan as the AI read it.</param>
    /// <param name="read">Its finish.</param>
    private static RoomFinish FinishFrom(PhotoPlan answer, PhotoPlanFinish read)
    {
        var plain = RoomFinish.Default;
        var basic = RoomDetails.Default;
        var fitted = RoomFittings.Default;
        var given = read.Fittings ?? fitted;
        var details = new RoomDetails(Known(read.Ceiling, basic.Ceiling), ColorOr(read.BeamColor, basic.BeamColor),
            [.. (read.Mouldings ?? []).Where(Enum.IsDefined).Distinct()], Known(read.Wainscot, basic.Wainscot), Known(read.Casing, basic.Casing));
        var fittings = new RoomFittings(Known(given.Fronts, fitted.Fronts), given.GlassUppers, Known(given.Handles, fitted.Handles), Known(given.Hardware, fitted.Hardware),
            Known(given.Sink, fitted.Sink), Known(given.Tap, fitted.Tap), Known(given.Basin, fitted.Basin), Known(given.Tiles, fitted.Tiles));
        var materials = Plans.FloorMaterials.GetValueOrDefault(answer.FloorType) ?? [];
        var material = materials.FirstOrDefault(m => string.Equals(m, (read.FloorMaterial ?? "").Trim(), StringComparison.OrdinalIgnoreCase)) ?? "";

        return new RoomFinish(answer.Walls, [], ColorOr(read.CeilingColor, plain.CeilingColor), ColorOr(read.TrimColor, plain.TrimColor), Known(read.TimeOfDay, plain.TimeOfDay),
            Known(read.Tone, plain.Tone), plain.North, details, fittings, material, Known(read.WallSheen, plain.WallSheen));
    }

    /// <summary>A color as read, or another when it isn't #RRGGBB.</summary>
    /// <param name="hex">The color as read.</param>
    /// <param name="otherwise">The color to keep instead.</param>
    private static HexColor ColorOr(string? hex, HexColor otherwise)
    {
        return HexColor.TryParse(hex, out var color) ? color : otherwise;
    }

    /// <summary>A choice as read, or another when it isn't one of the list's.</summary>
    /// <typeparam name="T">The list.</typeparam>
    /// <param name="value">The choice as read.</param>
    /// <param name="otherwise">The choice to keep instead.</param>
    private static T Known<T>(T value, T otherwise)
        where T : struct, Enum
    {
        return Enum.IsDefined(value) ? value : otherwise;
    }

    /// <summary>A place on the plan kept between two ends (a value that isn't a number is taken as the far one).</summary>
    /// <param name="value">The place, in centimetres.</param>
    /// <param name="min">The nearest it may be.</param>
    /// <param name="max">The farthest it may be.</param>
    private static double Inside(double value, double min, double max)
    {
        return double.IsFinite(value) ? Math.Clamp(value, min, max) : max;
    }

    /// <summary>
    /// A size the AI judged, kept to what a plan allows. One above the largest allowed is taken as centimetres (the AI
    /// once answered a 4.6 m room as 460), since no room is that big.
    /// </summary>
    /// <param name="value">The size, in metres (or centimetres when above <paramref name="max"/>).</param>
    /// <param name="min">The smallest allowed, in metres.</param>
    /// <param name="max">The largest allowed, in metres.</param>
    private static double Metres(double value, double min, double max)
    {
        var metres = value > max ? value / 100 : value;

        return double.IsFinite(metres) ? Math.Round(Math.Clamp(metres, min, max), 1) : min;
    }

    /// <summary>
    /// A kitchen unit's worktop from the photo's: its material and color, and its backsplash along a wall (an island has
    /// none); the usual white quartz with an upstand where the photo's is missing or unknown.
    /// </summary>
    /// <param name="read">The worktop as read, if any.</param>
    /// <param name="spot">Where the unit's worktop is.</param>
    private static Worktop WorktopOf(PhotoPlanWorktop? read, WorktopSpot spot)
    {
        var white = HexColor.Parse(Constants.Builder.Layout.WorktopColor);
        var material = read is not null && Constants.Builder.Layout.WorktopMaterials.Contains(read.Material) ? read.Material : Constants.Builder.Layout.WorktopMaterial;
        var color = read is not null && HexColor.TryParse(read.Color, out var c) ? c : white;
        var behind = read is not null && Enum.IsDefined(read.Backsplash) ? read.Backsplash : BacksplashKind.Upstand;
        var behindColor = read is not null && HexColor.TryParse(read.BacksplashColor, out var b) ? b : color;

        return new Worktop(material, color, spot is WorktopSpot.Island ? BacksplashKind.None : behind, behindColor);
    }

    /// <summary>
    /// The wall nearest a place on the plan, and how far along it the place is, from the wall's left end as seen from
    /// inside facing it (the back wall's is the left corner, the right wall's its back corner, the left wall's its front corner).
    /// </summary>
    /// <param name="x">Across the plan, in centimetres.</param>
    /// <param name="y">Down the plan, in centimetres.</param>
    /// <param name="width">The room's width, in centimetres.</param>
    /// <param name="length">The room's length, in centimetres.</param>
    private static (PlanWall Wall, double Along) NearestWall(double x, double y, double width, double length)
    {
        (PlanWall Wall, double Distance, double Along)[] walls =
            [(PlanWall.Back, y, x), (PlanWall.Right, width - x, y), (PlanWall.Front, length - y, width - x), (PlanWall.Left, x, length - y)];
        var nearest = walls.MinBy(w => w.Distance);

        return (nearest.Wall, nearest.Along);
    }

    /// <summary>
    /// One object of the answer as a plan object: its catalog object's variation gives its name, shape and outline, the
    /// answer its place, size, color, material and the decorations it shows (those its catalog object offers). A kitchen
    /// unit gets the photo's worktop. A thing on a wall answered as standing on the floor goes on the wall nearest its
    /// place. One the domain refuses (a size out of range, say) is left out.
    /// </summary>
    /// <param name="o">The object as read.</param>
    /// <param name="byKey">The catalog by key.</param>
    /// <param name="width">The room's width, in centimetres.</param>
    /// <param name="length">The room's length, in centimetres.</param>
    /// <param name="worktop">The kitchen's worktop as read, if any.</param>
    /// <param name="leftOut">The names of the objects left out.</param>
    private static PlanItem? ToItem(PhotoPlanItem o, Dictionary<string, CatalogObject> byKey, double width, double length, PhotoPlanWorktop? worktop, List<string> leftOut)
    {
        if (!byKey.TryGetValue(o.Key, out var found))
        {
            return null;
        }

        var variant = found.Variants?.FirstOrDefault(v => v.Key == o.Variant) ?? (found.Variants is { Count: > 0 } all ? all[0] : null);
        var (label, shape, form) = variant is null ? (found.Label, found.Shape, found.Form) : (variant.Label, variant.Shape, variant.Form);
        var onWall = shape.IsOnWall();
        var color = HexColor.TryParse(o.Color, out var parsed) ? parsed : found.Color;
        var (offered, usual) = variant is null ? (found.Materials, found.Material) : (variant.Materials, variant.Material);
        var material = (offered ?? []).Contains(o.Material) ? o.Material : usual;
        var (wall, along) = o.Wall is { } given ? (given, o.Along) : NearestWall(o.X, o.Y, width, length);
        var shown = (o.Decorations ?? []).Where(d => (found.Decorations ?? []).Contains(d)).Distinct().Take(Plans.MaxDecorations).ToList();
        var decorations = shown.Count > 0 ? new ItemDecorations(shown) : null;
        var top = found.Worktop is { } spot && shape is ItemShape.Box ? WorktopOf(worktop, spot) : null;

        try
        {
            return onWall
                ? new PlanItem(label, shape, along, 0, o.Width, o.Depth, o.Height, 0, color, (int)wall, o.Elevation, form, decorations: decorations, material: material)
                : new PlanItem(label, shape, o.X, o.Y, o.Width, o.Depth, o.Height, o.Rotation, color, form: form, decorations: decorations, material: material,
                    worktop: top);
        }
        catch (DomainException)
        {
            leftOut.Add(label);

            return null;
        }
    }
}
