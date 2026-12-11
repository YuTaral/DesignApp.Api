using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using DesignApp.Application.Objects;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Extensions;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;
using B = DesignApp.Application.Constants.Builder;
using C = DesignApp.Application.Constants.Builder.Camera;

namespace DesignApp.Application.Helpers;

/// <summary>
/// Writes the image model's instruction for a built room straight from its plan, so every number is exact: the room's
/// size as the photo sees it, the walls' and floor's colors and the floor's material, and each object with its color,
/// its distances from the left wall and the far wall, its size and which way it faces, then the windows and doors and
/// the things hung on the walls in view, leaving out whatever the 3D view's camera can't see (beside or behind it, or
/// behind an inner corner of a room that isn't a rectangle). It keeps the rest of the room empty. The style the user
/// chose and their own instructions come right after the opening.
/// </summary>
/// <remarks>
/// The photo looks at <see cref="RoomPlan.View"/> from straight across the room (<see cref="RoomOutline.Facing"/>), so
/// the plan's coordinates (centimetres from its top-left corner seen from above) are turned into the photo's: across
/// from its left wall (the room's farthest point to the left), and deep from its far wall. A rectangle's prompt names
/// its walls as before; another outline adds a sentence on the walls in view and names walls by where they are. From a
/// near corner (<see cref="RoomPlan.Corner"/>) the walls keep those names, and the camera sentence says which shows where.
/// </remarks>
public static partial class PlanPrompt
{
    /// <summary>The instruction for a plan.</summary>
    /// <param name="plan">The room.</param>
    /// <param name="style">The interior style of the photo.</param>
    /// <param name="instructions">The user's own extra instructions, if any.</param>
    /// <param name="shot">The view the photo is made from; the room's own (<see cref="RoomPlan.View"/> and <see cref="RoomPlan.Corner"/>) when missing.</param>
    /// <param name="referenced">Whether a photo of the same room from another view is sent with the render, for every object to keep its look.</param>
    /// <param name="look">
    /// Exact: the render turned into a photo, colors named to the hex code. Realistic: a photograph with the render only a
    /// layout sketch, said without "the render" and without hex codes (see <see cref="PhotoLook.Realistic"/>).
    /// </param>
    /// <param name="productReferences">Whether the second image is a product contact sheet.</param>
    /// <param name="visibleBoxes">The current view's mask-derived visible objects, when supplied for placement.</param>
    /// <param name="uploadedReferences">Whether the contact sheet contains marked uploaded products.</param>
    /// <returns>The prompt.</returns>
    public static string Write(
        RoomPlan plan, PhotoStyle style = PhotoStyle.AsBuilt, string? instructions = null, PlanShot? shot = null, bool referenced = false,
        PhotoLook look = PhotoLook.Exact, bool productReferences = false, IReadOnlyList<ItemBox>? visibleBoxes = null, bool uploadedReferences = false)
    {
        ArgumentNullException.ThrowIfNull(plan);
        var culture = CultureInfo.InvariantCulture;
        var (view, corner) = shot is null ? (plan.View, plan.Corner) : (shot.View, shot.Corner);
        var frame = new Frame(plan.Outline, view, corner, plan.CameraSpot);
        var text = new StringBuilder();
        var camera = new PlanCamera(frame.Across, plan.Height * 100, frame.Pose);
        var visibleItems = visibleBoxes?.Where(box => !box.Occluded).Select(box => plan.Items[box.Item]).ToHashSet(ReferenceEqualityComparer.Instance);
        var obscured = visibleBoxes?.Where(box => box.Occluded).Select(box => plan.Items[box.Item].Label).Distinct().ToArray();
        var candidates = visibleItems is null ? plan.Items : plan.Items.Where(item => visibleItems.Contains(item)).ToArray();
        var standing = candidates
            .Where(i => i.Wall is null && !i.Shape.IsZone() && !i.Shape.IsCeilingLight() && !AtCamera(i, frame.Camera))
            .Select(item => (Item: item, Seen: Look(Footprint(item), frame, camera, B.Camera.LeastShown)))
            .Where(seen => seen.Seen.Edges is not null)
            .ToList();
        var openings = candidates
            .Where(i => i.Shape.IsOpening() && frame.Faces(i.Wall!.Value))
            .Select(item => (Item: item, Seen: Look(OnWallPoints(item, plan.Outline, 0), frame, camera)))
            .Where(seen => seen.Seen.Edges is not null)
            .ToList();
        var mounted = candidates
            .Where(i => i.Shape.IsMounted() && frame.Faces(i.Wall!.Value))
            .Select(item => (Item: item, Seen: Look(OnWallPoints(item, plan.Outline, item.Depth), frame, camera)))
            .Where(seen => seen.Seen.Edges is not null)
            .ToList();
        var ceiling = candidates
            .Where(i => i.Shape.IsCeilingLight())
            .Select(item => (Item: item, Seen: Look(Hanging(item, plan.Height * 100), frame, camera)))
            .Where(seen => seen.Seen.Edges is not null)
            .ToList();
        // Decorations are drawn only on objects the photo shows, so only those decide the sentence.
        var decorated = standing.Concat(openings).Concat(mounted).Any(seen => !seen.Item.Decorations.IsEmpty);
        var realistic = look == PhotoLook.Realistic;
        var room = RoomWords(plan.RoomType);
        var visible = standing.Concat(openings).Concat(mounted).Concat(ceiling).Select(seen => seen.Item).ToList();
        var construction = visible.Any(item => item.Style is >= ObjectStyle.BenchSeat);
        var details = visible.SelectMany(item => new[] { PlacementDetail(item, plan.Height * 100), PresetDetail(item, frame) })
            .OfType<string>().Distinct().ToList();

        text.Append((realistic, referenced) switch
        {
            (true, true) when productReferences => B.Prompt.RealisticIntroWithProductReferences(room),
            (true, true) => B.Prompt.RealisticIntroWithReference(room),
            (true, false) => B.Prompt.RealisticIntro(room),
            (false, true) => B.Prompt.IntroWithReference(room),
            _ => B.Prompt.Intro(room),
        });

        if (uploadedReferences)
        {
            text.Append(culture, $" {B.Prompt.UploadedProductReference}");
        }

        if (obscured is { Length: > 0 })
        {
            text.Append(culture, $" {B.Prompt.ObscuredFurniture(string.Join(", ", obscured))}");
        }

        // The style and the user's own words come early: at the end of a long prompt the image model ignored them.
        if (B.Prompt.Style(style) is { Length: > 0 } styled)
        {
            text.Append(culture, $" {styled}");
            text.Append(Kept(standing.Concat(mounted).Concat(ceiling).Select(seen => seen.Item).ToList()));
        }

        if (instructions?.Trim().TrimEnd('.') is { Length: > 0 } extra)
        {
            text.Append(culture, $" {B.Prompt.Extra(extra)}");
        }

        if (openings.Count == 0)
        {
            text.Append(culture, $" {B.Prompt.UninterruptedWalls}");
        }

        if (construction || details.Count > 0)
        {
            text.Append(culture, $" {B.Prompt.KeepConstruction}");

            if (openings.Count > 0)
            {
                text.Append(culture, $" {B.Prompt.KeepOpenings}");
            }

            if (visible.Any(item => item.Style is >= ObjectStyle.SlabBarFront))
            {
                details.Insert(0, B.Prompt.KitchenConstruction);
            }

            if (details.Count > 0)
            {
                text.Append(B.Prompt.ConstructionHeading);
                text.Append(string.Join(" ", details));
            }
        }

        text.Append(culture, $" {B.Prompt.Room(Cm(frame.Across), Cm(frame.Deep), Cm(plan.Height * 100))}");

        if (!plan.Outline.IsRectangle && Walls(frame, camera, plan.Height * 100) is { Length: > 0 } walls)
        {
            text.Append(culture, $" {B.Prompt.Shape(walls)}");
        }

        text.Append(culture, $" {Surfaces(plan, frame, openings.Count > 0)} {Light(plan)}");
        text.Append(Zones(plan, frame, camera));
        text.Append(culture, $" {frame.CameraPlace.Sentence(frame.Pose)}");
        text.Append(culture, $" {(realistic ? B.Prompt.RealisticContents : decorated ? B.Prompt.WithDecorations : B.Prompt.Undecorated)}");

        if (standing.Count > 0)
        {
            text.Append(culture, $" {B.Prompt.ObjectsHeading}");
            text.Append(string.Join("; ", standing.Select((seen, n) => $"{n + 1}. {Standing(seen.Item, frame)}{Cut(seen.Seen)}{Decorations(seen.Item)}{Switch(seen.Item, plan)}")));
            text.Append('.');
        }

        if (openings.Count > 0)
        {
            text.Append(culture, $" {B.Prompt.OpeningsHeading}{string.Join("; ", openings.Select(seen => OnWall(seen.Item, frame) + Cut(seen.Seen) + Decorations(seen.Item)))}.");
        }

        if (mounted.Count > 0)
        {
            text.Append(culture, $" {B.Prompt.MountedHeading}{string.Join("; ", mounted.Select(seen => Hung(seen.Item, frame) + Cut(seen.Seen) + Decorations(seen.Item) + Switch(seen.Item, plan)))}.");
        }

        if (ceiling.Count > 0)
        {
            text.Append(culture, $" {B.Prompt.CeilingHeading}{string.Join("; ", ceiling.Select(seen => Ceiling(seen.Item, frame) + Cut(seen.Seen) + Switch(seen.Item, plan)))}.");
        }

        if (standing.Count > 0 || mounted.Count > 0)
        {
            text.Append(culture, $" {(realistic ? B.Prompt.RealisticKeepColors : B.Prompt.KeepColors)}");
        }

        // A realistic photo names its colors in words only.
        return realistic ? HexCode().Replace(text.ToString(), "") : text.ToString();
    }

    /// <summary>
    /// The walls' finish and color, the accent wall (when the photo sees it), the ceiling and its light, the trim and the
    /// floor.
    /// </summary>
    /// <param name="plan">The room.</param>
    /// <param name="frame">The photo's frame.</param>
    /// <param name="openings">Whether a window or door is shown: only then are their casings named.</param>
    private static string Surfaces(RoomPlan plan, Frame frame, bool openings)
    {
        return Surfaces(plan, frame.Name, openings);
    }

    /// <summary>The walls (with those in their own finish, named as the view sees them), the ceiling and its light, the trim, and the floor.</summary>
    /// <param name="plan">The room.</param>
    /// <param name="wallName">Names a wall by its number; <c>null</c> for a wall the view doesn't show.</param>
    /// <param name="openings">Whether a window or door is shown: only then are their casings named.</param>
    internal static string Surfaces(RoomPlan plan, Func<int, string?> wallName, bool openings)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(wallName);

        var finish = plan.Finish;
        var walls = Look(finish.Walls, plan.WallColor, finish.WallSheen);
        var own = finish.OwnWalls
            .Select(w => (Name: wallName(w.Wall), Look: Look(w.Finish, w.Color, finish.WallSheen)))
            .Where(w => w.Name is not null)
            .Select(w => B.Prompt.OwnWall(w.Name!, w.Look));

        var surfaces = B.Prompt.Surfaces(walls, string.Join(B.Prompt.OwnWallsJoin, own), Color(finish.CeilingColor), Color(finish.TrimColor),
            B.Prompt.FloorWords(plan.FloorType, finish.FloorMaterial), Color(plan.FloorColor));
        var more = string.Join(" ", new[] { Details(finish, openings), Fittings(plan) }.Where(s => s.Length > 0));

        return more.Length == 0 ? surfaces : $"{surfaces} {more}";
    }

    /// <summary>
    /// How the room is fitted, in up to four sentences, each only for what it has: its cabinets' fronts, handles and
    /// hardware (with cabinetry), the kitchen sink and tap (with a sink unit), the vanity's basin (with a vanity), and
    /// how its tiles are laid (with tiles anywhere).
    /// </summary>
    /// <param name="plan">The room.</param>
    internal static string Fittings(RoomPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);

        var fit = plan.Finish.Fittings;
        var sentences = new List<string>();

        if (plan.HasCabinets())
        {
            sentences.Add(B.Prompt.Cabinets(fit.Fronts, fit.Handles, fit.GlassUppers && plan.HasUpperCabinets(), fit.Hardware));
        }

        if (plan.HasSink())
        {
            var sink = plan.HasOnlyApronSinks() ? KitchenSink.Farmhouse : fit.Sink;

            sentences.Add(B.Prompt.Sink(sink, fit.Tap));
        }

        if (plan.HasVanity())
        {
            sentences.Add(B.Prompt.Basin(fit.Basin));
        }

        if (plan.UsesTiles())
        {
            var (walls, floor, backsplash) = plan.Tiled();
            var defaultBacksplash = backsplash && plan.Items.Any(i => i.Worktop is { Backsplash: BacksplashKind.Tiles, BacksplashTiles: null });
            var places = new[]
            {
                (HasTiles: floor, Place: B.Prompt.TilePlaces.Floor, Pattern: fit.FloorTiles ?? fit.Tiles),
                (HasTiles: walls, Place: B.Prompt.TilePlaces.Walls, Pattern: fit.WallTiles ?? fit.Tiles),
                (HasTiles: defaultBacksplash, Place: B.Prompt.TilePlaces.Backsplash, Pattern: fit.BacksplashTiles ?? fit.Tiles),
            }.Where(p => p.HasTiles).GroupBy(p => p.Pattern);

            foreach (var group in places)
            {
                sentences.Add(B.Prompt.TilesLaid(group.Key, group.Select(p => p.Place).ToList()));
            }
        }

        return string.Join(" ", sentences);
    }

    /// <summary>
    /// The room's architecture in up to two sentences: the ceiling's shape (none for a flat one), and the walls' mouldings,
    /// wainscoting and casings with the trim's color (none when the room has none of them).
    /// </summary>
    /// <param name="finish">The room's finish.</param>
    /// <param name="openings">Whether a window or door is shown: only then are their casings named.</param>
    internal static string Details(RoomFinish finish, bool openings)
    {
        ArgumentNullException.ThrowIfNull(finish);

        var details = finish.Details;
        var ceiling = B.Prompt.CeilingShape(details.Ceiling, Color(details.BeamColor));
        var parts = details.Mouldings.Select(B.Prompt.MouldingWords).ToList();
        var casing = openings ? B.Prompt.CasingWords(details.Casing) : "";

        if (details.Wainscot != Wainscot.None)
        {
            parts.Add(B.Prompt.WainscotWords(details.Wainscot, $"{Cm(Plans.WainscotHeight)} cm"));
        }

        if (casing.Length > 0)
        {
            parts.Add(casing);
        }

        var trim = parts.Count == 0 ? "" : B.Prompt.Trim(parts, Color(finish.TrimColor));

        return string.Join(" ", new[] { ceiling, trim }.Where(s => s.Length > 0));
    }

    /// <summary>
    /// The areas of the floor and walls in their own materials that the photo sees, each as a sentence: where it is, how
    /// big, and its material and color. A wall's area counts only on a wall that faces the camera.
    /// </summary>
    /// <param name="plan">The room.</param>
    /// <param name="frame">The photo's frame.</param>
    /// <param name="camera">The photo's camera.</param>
    /// <returns>The sentences, each after a space; empty for none.</returns>
    private static string Zones(RoomPlan plan, Frame frame, PlanCamera camera)
    {
        var text = new StringBuilder();

        foreach (var item in plan.Items.Where(i => i.Shape is ItemShape.FloorZone && Look(Footprint(i), frame, camera).Edges is not null))
        {
            var (fromLeft, fromFar, across, deep) = AsSeen(item, frame);
            var floor = B.Prompt.FloorWords(Enum.Parse<FloorType>(item.Material));

            text.Append(' ').Append(B.Prompt.FloorZone(floor, Color(item.Color), Cm(across), Cm(deep), Cm(fromLeft), Cm(fromFar)));
        }

        foreach (var item in plan.Items.Where(i => i.Shape is ItemShape.WallZone && frame.Faces(i.Wall!.Value)
            && Look(OnWallPoints(i, plan.Outline, 0), frame, camera).Edges is not null))
        {
            var look = Look(Enum.Parse<WallFinish>(item.Material), item.Color, plan.Finish.WallSheen);

            text.Append(' ').Append(B.Prompt.WallZone(frame.Place(item.Wall!.Value, item.X), look, Cm(item.Width), Cm(item.Elevation),
                Cm(item.Elevation + item.Height)));
        }

        return text.ToString();
    }

    /// <summary>
    /// A wall finish with its color, such as "exposed brick in terracotta (#B5654A)"; paint with its sheen, such as
    /// "painted in high-gloss lacquered sage green (#A8B89A) that reflects the light".
    /// </summary>
    /// <param name="finish">The finish.</param>
    /// <param name="color">The color.</param>
    /// <param name="sheen">The room's paint sheen (for paint).</param>
    internal static string Look(WallFinish finish, HexColor color, PaintSheen sheen = PaintSheen.Matte)
    {
        return finish is WallFinish.Paint ? B.Prompt.Painted(sheen, Color(color)) : $"{B.Prompt.FinishWords(finish)} {Color(color)}";
    }

    /// <summary>An object on the floor: its color, where its middle is, its size as the photo sees it, and its facing.</summary>
    /// <param name="item">The object.</param>
    /// <param name="frame">The photo's frame.</param>
    private static string Standing(PlanItem item, Frame frame)
    {
        var (fromLeft, fromFar, across, deep) = AsSeen(item, frame);
        var facing = item.Shape is ItemShape.Rug or ItemShape.Cylinder or ItemShape.Plant or ItemShape.Lamp or ItemShape.Table
            ? ""
            : $", {frame.Facing(item.Rotation)}";
        var size = item.Shape is ItemShape.Rug
            ? B.Prompt.FlatSize(Cm(across), Cm(deep))
            : B.Prompt.Size(Cm(across), Cm(deep), Cm(item.Height));
        var appliance = IsAppliance(item) ? B.Prompt.Appliance : "";

        var showConstruction = item.Style != ObjectStyle.AsymmetricBookcase || ShowsFront(item, frame);

        return B.Prompt.Standing(Label(item, showConstruction), Looks(item), Cm(fromLeft), Cm(fromFar), size) + Outline(item, frame) + appliance + facing;
    }

    /// <summary>
    /// Where a thing on the floor is and how big, as the photo sees it: its middle's distances from the left and far walls,
    /// and its size across the photo and into it.
    /// </summary>
    /// <param name="item">The thing on the floor.</param>
    /// <param name="frame">The photo's frame.</param>
    private static (double FromLeft, double FromFar, double Across, double Deep) AsSeen(PlanItem item, Frame frame)
    {
        var (fromLeft, fromFar) = frame.Point(item.X, item.Y);
        var turned = item.Rotation % 180 != 0;
        var (planAcross, planAlong) = turned ? (item.Depth, item.Width) : (item.Width, item.Depth);
        var (across, deep) = frame.Sideways ? (planAlong, planAcross) : (planAcross, planAlong);

        return (fromLeft, fromFar, across, deep);
    }

    /// <summary>
    /// Whether an object stands within <see cref="B.Camera.Clearance"/> of the camera (the camera would be inside or
    /// against it): it is left out of the photo, as the browser leaves it out of the 3D view.
    /// </summary>
    /// <param name="item">The object standing on the floor.</param>
    /// <param name="camera">Where the camera stands, in cm on the plan.</param>
    internal static bool AtCamera(PlanItem item, OutlinePoint camera)
    {
        var turn = item.Rotation * Math.PI / 180;
        var (dx, dy) = (camera.X - item.X, camera.Y - item.Y);
        var along = Math.Max(Math.Abs(dx * Math.Cos(turn) + dy * Math.Sin(turn)) - item.Width / 2, 0);
        var across = Math.Max(Math.Abs(-dx * Math.Sin(turn) + dy * Math.Cos(turn)) - item.Depth / 2, 0);

        return Math.Sqrt(along * along + across * across) < B.Camera.Clearance;
    }

    /// <summary>Points over an object on the plan: a grid over its footprint, on the floor and at its top.</summary>
    /// <param name="item">The object on the floor.</param>
    private static IEnumerable<(double X, double Y, double Height)> Footprint(PlanItem item)
    {
        var turn = item.Rotation * Math.PI / 180;
        var (cos, sin) = (Math.Cos(turn), Math.Sin(turn));

        foreach (var x in PlanCamera.Steps(-item.Width / 2, item.Width / 2))
        {
            foreach (var y in PlanCamera.Steps(-item.Depth / 2, item.Depth / 2))
            {
                var (px, py) = (item.X + x * cos - y * sin, item.Y + x * sin + y * cos);

                yield return (px, py, 0);
                yield return (px, py, item.Height);
            }
        }
    }

    /// <summary>Points over a light on the ceiling: a grid over its footprint, at the ceiling and as low as it reaches.</summary>
    /// <param name="item">The ceiling light.</param>
    /// <param name="ceiling">The ceiling's height, in centimetres.</param>
    private static IEnumerable<(double X, double Y, double Height)> Hanging(PlanItem item, double ceiling)
    {
        return Footprint(item).Select(p => (p.X, p.Y, p.Height == 0 ? ceiling : ceiling - item.Height));
    }

    /// <summary>
    /// A light on the ceiling: its name with its color (and how many spotlights or spot heads), where its middle is as the
    /// photo sees it, its size, and how far down it reaches.
    /// </summary>
    /// <param name="item">The ceiling light.</param>
    /// <param name="frame">The photo's frame.</param>
    private static string Ceiling(PlanItem item, Frame frame)
    {
        var (fromLeft, fromFar, across, deep) = AsSeen(item, frame);
        var (spotsAcross, spotsDeep) = item.Spots();
        var count = item.Shape switch
        {
            ItemShape.Spotlight => B.Prompt.SpotCount(spotsAcross, spotsDeep),
            ItemShape.TrackLight => B.Prompt.TrackHeads(item.TrackHeads()),
            _ => "",
        };

        var placement = B.Prompt.Ceiling(Named(item) + count, Cm(fromLeft), Cm(fromFar), Cm(across), Cm(deep), Cm(item.Height));

        return item.Shape is ItemShape.Spotlight ? $"{placement}. {B.Prompt.SeparateRecessedSpots}" : placement;
    }

    /// <summary>Whether a lamp or light is on, after its description; nothing for what gives no light.</summary>
    /// <param name="item">The object.</param>
    /// <param name="plan">The room, for its time of day.</param>
    internal static string Switch(PlanItem item, RoomPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);

        return item.GivesLight() ? B.Prompt.Switched(item.IsOn(plan.Finish.TimeOfDay)) : "";
    }

    /// <summary>
    /// The light in the room: the time of day's mood; then, by day, which ways the windows face and whether the sun shines
    /// straight in through some of them; and the color of the lights that are on, if any are.
    /// </summary>
    /// <param name="plan">The room.</param>
    internal static string Light(RoomPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        var finish = plan.Finish;
        var text = new StringBuilder(B.Prompt.Mood(finish.TimeOfDay));
        // Each window's way, as a point of the compass: the plan's sides run clockwise from its back, as the compass does from north.
        var facing = plan.Items
            .Where(i => i.Shape is ItemShape.Window)
            .Select(i => ((int)plan.Outline.Walls[i.Wall!.Value].Side - (int)finish.North + 4) % 4)
            .Distinct()
            .Order()
            .ToList();
        var sun = B.Prompt.SunFrom(finish.TimeOfDay);

        if (sun is { } from && facing.Count > 0)
        {
            var ways = Listed([.. facing.Select(point => B.Prompt.Compass[point])]);

            text.Append(' ').Append(B.Prompt.Daylight(ways, finish.TimeOfDay, facing.Contains(from) ? B.Prompt.Compass[from] : null));
        }

        if (plan.Items.Any(i => i.IsOn(finish.TimeOfDay)))
        {
            text.Append(' ').Append(B.Prompt.Lit(B.Prompt.ToneWords(finish.Tone)));
        }

        return text.ToString();
    }

    /// <summary>Points over a window, door or hung thing on the plan: a grid over its face, out from its wall.</summary>
    /// <param name="item">The window, door or hung thing.</param>
    /// <param name="outline">The room's walls.</param>
    /// <param name="out">How far its face is out from the wall, in centimetres.</param>
    private static IEnumerable<(double X, double Y, double Height)> OnWallPoints(PlanItem item, RoomOutline outline, double @out)
    {
        var wall = outline.Walls[item.Wall!.Value];

        foreach (var along in PlanCamera.Steps(item.X - item.Width / 2, item.X + item.Width / 2))
        {
            var point = wall.Point(along);

            foreach (var height in PlanCamera.Steps(item.Elevation, item.Elevation + item.Height))
            {
                yield return (point.X + wall.NormalX * @out, point.Y + wall.NormalY * @out, height);
            }
        }
    }

    /// <summary>
    /// How much of a thing the photo shows, from points on it on the plan: the picture's edges that cut it (null when it is
    /// out of view), and whether a wall hides part of it (only in a room that isn't a rectangle).
    /// </summary>
    /// <param name="points">Points on it: across and down the plan, and above the floor.</param>
    /// <param name="frame">The photo's frame.</param>
    /// <param name="camera">The camera.</param>
    /// <param name="leastShare">The least share of the points the picture must show.</param>
    private static Seen Look(IEnumerable<(double X, double Y, double Height)> points, Frame frame, PlanCamera camera, double leastShare = 0)
    {
        var all = points.ToList();
        var open = frame.Outline.IsRectangle ? all : all.Where(p => frame.Outline.Sees(frame.Camera, new OutlinePoint(p.X, p.Y))).ToList();
        var edges = open.Count == 0 ? null : camera.Sees(open.Select(p => ToPhoto(frame, p)), leastShare);

        return new Seen(edges, edges is not null && open.Count < all.Count);
    }

    /// <summary>A point of the plan, with its height, as the photo's distances.</summary>
    /// <param name="frame">The photo's frame.</param>
    /// <param name="point">Across and down the plan, and above the floor.</param>
    private static (double FromLeft, double FromFar, double Height) ToPhoto(Frame frame, (double X, double Y, double Height) point)
    {
        var (fromLeft, fromFar) = frame.Point(point.X, point.Y);

        return (fromLeft, fromFar, point.Height);
    }

    /// <summary>
    /// The walls of a room that isn't a rectangle as the photo sees them, besides the far wall: each wall facing the
    /// camera in front of it, and each side wall, with where it runs.
    /// </summary>
    /// <param name="frame">The photo's frame.</param>
    /// <param name="camera">The camera.</param>
    /// <param name="ceiling">The ceiling's height, in centimetres.</param>
    /// <returns>The walls in words, or nothing when none is in view.</returns>
    private static string Walls(Frame frame, PlanCamera camera, double ceiling)
    {
        var described = new List<string>();

        for (var index = 0; index < frame.Outline.Walls.Count; index++)
        {
            var wall = frame.Outline.Walls[index];

            if (index == frame.View || !frame.Faces(index))
            {
                continue;
            }

            var points = PlanCamera.Steps(0, wall.Length)
                .SelectMany(along => new[] { (wall.Point(along), 0.0), (wall.Point(along), ceiling) })
                .Select(p => (p.Item1.X, p.Item1.Y, p.Item2));

            if (Look(points, frame, camera).Edges is null)
            {
                continue;
            }

            var (startLeft, startFar) = frame.Point(wall.Start.X, wall.Start.Y);
            var (endLeft, endFar) = frame.Point(wall.End.X, wall.End.Y);

            described.Add(frame.Parallel(index)
                ? B.Prompt.StepWall(Cm(startFar), Cm(Math.Min(startLeft, endLeft)), Cm(Math.Max(startLeft, endLeft)))
                : B.Prompt.SideWall(frame.OnLeft(index), Cm(startLeft), Cm(Math.Min(startFar, endFar)), Cm(Math.Max(startFar, endFar))));
        }

        return string.Join("; ", described);
    }

    /// <summary>A window's curtains or blinds, a kitchen unit's worktop, and the decorations the user put on an object, as words after it, or none.</summary>
    /// <param name="item">The object.</param>
    private static string Decorations(PlanItem item)
    {
        var names = item.Decorations.Names;
        var covering = item.Covering is { } c
            ? B.Prompt.Covered(c.Kind, c.Fabric.Length == 0 ? "" : c.Fabric + " ", Color(c.Color), B.Prompt.LengthWords(c.Length), c.Style)
            : "";
        var worktop = item.Worktop is { } t ? B.Prompt.Topped(t.Material, Color(t.Color), t.Backsplash, Color(t.BacksplashColor), t.BacksplashTiles) : "";

        var fitted = item.Kitchen is { } kitchen ? B.Prompt.Fitted(kitchen, Color) : "";

        return covering + worktop + fitted + (names.Count == 0 ? "" : B.Prompt.Decorated(Listed(names)));
    }

    /// <summary>
    /// What a style must leave alone in this room, by name: its appliances stay plain, and every other object keeps its
    /// color. Rugs and plants are left out (a style hardly changes them).
    /// </summary>
    /// <param name="inView">The objects on the floor the photo shows.</param>
    /// <returns>The sentences, each after a space, or nothing.</returns>
    private static string Kept(IReadOnlyList<PlanItem> inView)
    {
        var appliances = inView.Where(IsAppliance).Select(i => $"the {Label(i)}").Distinct().ToList();
        var colored = inView
            .Where(i => !IsAppliance(i) && i.Shape is not (ItemShape.Rug or ItemShape.Plant))
            .Select(i => B.Prompt.KeepsColor(i.Shape is ItemShape.Picture ? B.Prompt.FrameOf(Label(i)) : Label(i), ColorName(i.Color)))
            .Distinct()
            .ToList();
        var text = "";

        if (appliances.Count > 0)
        {
            text += $" {B.Prompt.PlainAppliances(Listed(appliances), appliances.Count)}";
        }

        if (colored.Count > 0)
        {
            text += $" {B.Prompt.KeptColors(Listed(colored))}";
        }

        return text;
    }

    /// <summary>Whether an object is an appliance (a fridge, a cooker...), which the style leaves plain.</summary>
    /// <param name="item">The object.</param>
    private static bool IsAppliance(PlanItem item)
    {
        return B.Prompt.ApplianceWords.Any(word => item.Label.Contains(word, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Names as words: "a", "a and b", "a, b and c".</summary>
    /// <param name="names">The names.</param>
    private static string Listed(IReadOnlyList<string> names)
    {
        return names.Count == 1 ? names[0] : $"{string.Join(", ", names.Take(names.Count - 1))} and {names[^1]}";
    }

    /// <summary>The words for a thing the photo shows only part of, or none when it is all in view.</summary>
    /// <param name="seen">How much of it the photo shows.</param>
    private static string Cut(Seen seen)
    {
        var cut = seen.Edges is { Count: > 0 } edges ? B.Prompt.CutBy(edges) : "";

        return seen.Hidden ? cut + B.Prompt.PartlyHidden : cut;
    }

    /// <summary>
    /// An object's outline when it isn't a rectangle: an L or a P (how deep its runs are, where its leg's middle is, and
    /// a P's chaise) or an ellipse (round or oval).
    /// </summary>
    /// <param name="item">The object.</param>
    /// <param name="frame">The photo's frame.</param>
    private static string Outline(PlanItem item, Frame frame)
    {
        switch (item.Form)
        {
            case ItemForm.LShaped or ItemForm.PShaped:
            {
                // Before turning the back run is at -y and the leg at its right end (left when mirrored), between the run and a P's chaise.
                var parts = item.Parts ?? ItemParts.Default(item.Form, item.Width, item.Depth);
                var (legLeft, legFar) = PartMiddle(item, frame, parts.Side * (item.Width / 2 - parts.LegWidth / 2), (parts.RunDepth - parts.ChaiseDepth) / 2);

                if (item.Form == ItemForm.LShaped)
                {
                    return B.Prompt.LShaped(Cm(parts.RunDepth), Cm(parts.LegWidth), Cm(legLeft), Cm(legFar));
                }

                var (chaiseLeft, chaiseFar) = PartMiddle(item, frame, parts.Side * (item.Width / 2 - parts.ChaiseWidth / 2), item.Depth / 2 - parts.ChaiseDepth / 2);

                return B.Prompt.PShaped(Cm(parts.RunDepth), Cm(parts.LegWidth), Cm(legLeft), Cm(legFar),
                    Cm(parts.ChaiseWidth), Cm(parts.ChaiseDepth), Cm(chaiseLeft), Cm(chaiseFar));
            }
            case ItemForm.Round:
            {
                return Math.Abs(item.Width - item.Depth) < 1 ? B.Prompt.RoundForm : B.Prompt.OvalForm;
            }
            default:
            {
                var tableTop = TableTop(item.Form);

                return tableTop is null ? "" : B.Prompt.TableTop(tableTop);
            }
        }
    }

    /// <summary>The selected tabletop shape, or <c>null</c> for a catalog's original outline.</summary>
    /// <param name="form">The saved outline.</param>
    private static string? TableTop(ItemForm form)
    {
        return form switch
        {
            ItemForm.Rectangular => "rectangular",
            ItemForm.Square => "square",
            ItemForm.Circular => "circular",
            ItemForm.Oval => "oval",
            ItemForm.Hexagonal => "hexagonal",
            ItemForm.Octagonal => "octagonal",
            _ => null,
        };
    }

    /// <summary>Where a part's middle is, as the photo sees it: from the object's middle before turning, turned clockwise.</summary>
    /// <param name="item">The object.</param>
    /// <param name="frame">The photo's frame.</param>
    /// <param name="x">The part's middle across the object before turning, from the object's middle.</param>
    /// <param name="y">The part's middle along the object before turning (towards its front), from the object's middle.</param>
    private static (double FromLeft, double FromFar) PartMiddle(PlanItem item, Frame frame, double x, double y)
    {
        var turn = item.Rotation * Math.PI / 180;
        var (dx, dy) = (x * Math.Cos(turn) - y * Math.Sin(turn), x * Math.Sin(turn) + y * Math.Cos(turn));

        return frame.Point(item.X + dx, item.Y + dy);
    }

    /// <summary>A window or door on a wall in view: which wall, where along it, its size and its height above the floor.</summary>
    /// <param name="item">The window or door.</param>
    /// <param name="frame">The photo's frame.</param>
    private static string OnWall(PlanItem item, Frame frame)
    {
        var where = frame.Place(item.Wall!.Value, item.X);

        return B.Prompt.Opening(Label(item), Looks(item), where, Cm(item.Width), Cm(item.Height), Cm(item.Elevation));
    }

    /// <summary>A thing hung on a wall in view: which wall, where along it, its size, its height above the floor and how far it sticks out.</summary>
    /// <param name="item">The hung thing.</param>
    /// <param name="frame">The photo's frame.</param>
    private static string Hung(PlanItem item, Frame frame)
    {
        var where = frame.Place(item.Wall!.Value, item.X);

        return B.Prompt.Mounted(Named(item), where, Cm(item.Width), Cm(item.Height), Cm(item.Elevation), Cm(item.Depth));
    }

    /// <summary>An object in a few words for the image model: its color and name, and its decorations, if any.</summary>
    /// <param name="item">The object.</param>
    /// <returns>Such as "warm grey (#8A8580) three-seat sofa, decorated with cushions".</returns>
    public static string Describe(PlanItem item)
    {
        return Describe(item, "");
    }

    /// <summary>
    /// An object as its box in one view describes it: its color and name, its real size, and how the view sees it
    /// (facing which way, and side-on, or at an angle on a side wall), then its decorations.
    /// </summary>
    /// <param name="plan">The room.</param>
    /// <param name="item">The object.</param>
    /// <param name="shot">The view.</param>
    /// <returns>Such as "black coat hook rail, 80 cm wide, on the right wall, seen at an angle, decorated with coats".</returns>
    public static string InView(RoomPlan plan, PlanItem item, PlanShot shot)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(shot);
        var frame = new Frame(plan.Outline, shot.View, shot.Corner, plan.CameraSpot);

        if (item.Wall is int wall)
        {
            var name = frame.Name(wall);
            var seen = wall == frame.View ? B.Prompt.FacingOnFarWall : name is null ? "" : $"on {name}, {B.Prompt.SeenAtAngle}";

            return Describe(item, B.Prompt.InBox(Cm(item.Width), null, seen));
        }

        if (HasChairs(item))
        {
            var chairs = SeenSideways(frame.Facing(item.Rotation)) ? B.Prompt.ChairsNearAndFar : B.Prompt.ChairsLeftAndRight;

            return Describe(item, B.Prompt.InBox(Cm(item.Width), Cm(item.Depth), chairs));
        }

        var turned = item.Shape is not (ItemShape.Rug or ItemShape.Cylinder or ItemShape.Plant or ItemShape.Lamp or ItemShape.Table) && !item.Shape.IsCeilingLight();
        var facing = turned ? frame.Facing(item.Rotation) : "";
        var angle = SeenSideways(facing) ? $"{facing}, {B.Prompt.SeenSideOn}" : facing;

        var description = Describe(item, B.Prompt.InBox(Cm(item.Width), Cm(item.Depth), angle));
        var furnitureDetail = FurnitureFaceDetail(item);

        return furnitureDetail is null ? description : $"{description}. {furnitureDetail}";
    }

    /// <summary>Whether an object is a kids' table drawn with its two chairs, one on each side of it.</summary>
    /// <param name="item">The object.</param>
    /// <returns>Whether it has the chairs.</returns>
    internal static bool HasChairs(PlanItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return B.Prompt.KidsTablesWithChairs.Any(ending => item.Label.EndsWith(ending, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Whether an object facing this way shows the view its side.</summary>
    /// <param name="facing">The words for which way it faces.</param>
    private static bool SeenSideways(string facing)
    {
        return facing is B.Prompt.FacingLeft or B.Prompt.FacingRight or B.Prompt.FacingLeftWall or B.Prompt.FacingRightWall;
    }

    /// <summary>An object in a few words with something about it between its name and its decorations, such as its width.</summary>
    /// <param name="item">The object.</param>
    /// <param name="after">The words after its name, such as ", 220 cm wide".</param>
    internal static string Describe(PlanItem item, string after)
    {
        ArgumentNullException.ThrowIfNull(item);

        return $"{Named(item)}{after}{Decorations(item)}";
    }

    /// <summary>
    /// An object's name with its color and material: before it ("warm grey (#8A8580) velvet sofa"), or as its frame's for
    /// a picture ("print in a black (#2A2A2A) oak frame").
    /// </summary>
    /// <param name="item">The object.</param>
    private static string Named(PlanItem item)
    {
        return item.Shape is ItemShape.Picture ? B.Prompt.Framed(Label(item), Looks(item)) : $"{Looks(item)} {Label(item)}";
    }

    /// <summary>An object's name without a material it isn't made of (see <see cref="NameMaterials"/>).</summary>
    /// <param name="item">The object.</param>
    /// <param name="showConstruction">Whether the construction features are visible from this angle.</param>
    private static string Label(PlanItem item, bool showConstruction = true)
    {
        var name = NameMaterials.Fitted(item.Label, item.Material);
        if (TableTop(item.Form) is not null)
        {
            var withoutShape = TableNameShape().Replace(name, "").Trim();
            name = withoutShape.Length == 0 ? name : withoutShape;
        }

        const string oakLegs = " with oak legs";
        if (item.Style is ObjectStyle.BoxFrameStool && name.EndsWith(oakLegs, StringComparison.OrdinalIgnoreCase))
        {
            name = name[..^oakLegs.Length];
        }

        if (item.Shape is ItemShape.Niche && item.Style is ObjectStyle.PlainNiche or ObjectStyle.LinedNiche)
        {
            name = B.Prompt.ShelfFreeNiche;
        }

        if (item.Shape is ItemShape.Window && item.Style is not null && item.Label.Equals(B.Prompt.SlidingGlassDoor, StringComparison.OrdinalIgnoreCase))
        {
            return name;
        }

        if (!showConstruction)
        {
            return name;
        }


        var style = item.Style switch
        {
            ObjectStyle.MidCentury => "mid-century modern",
            ObjectStyle.BenchSeat => "bench seat, slim arms",
            ObjectStyle.RolledTufted => "rolled arms, button backs",
            ObjectStyle.PillowBack => "loose pillow backs, wide arms",
            ObjectStyle.TrackArms => "track arms, divided cushions",
            ObjectStyle.ChannelBack => "channel-stitched back, rounded arms",
            ObjectStyle.CrossedTrestle => "crossed trestle, thick top",
            ObjectStyle.MetalGlass => "metal frame, glass top",
            ObjectStyle.PedestalTop => "pedestal base, beveled top",
            ObjectStyle.OpenShelf => "open lower shelf, solid top",
            ObjectStyle.DrawerStorage => "concealed drawer, slab top",
            ObjectStyle.OpenMedia => "open media shelves, low plinth",
            ObjectStyle.SlattedMedia => "slatted doors, center bay",
            ObjectStyle.DrawerMedia => "wide drawers, raised legs",
            ObjectStyle.GlassMedia => "glass doors, metal base",
            ObjectStyle.ShakerMedia => "framed doors, open equipment shelf",
            ObjectStyle.BorderedRug => "double border, inset field",
            ObjectStyle.StripedRug => "wide bands, contrast stripes",
            ObjectStyle.DiamondRug => "diamond lattice, inset border",
            ObjectStyle.RibbedRug => "ribbed weave, tonal bands",
            ObjectStyle.MedallionRug => "central medallion, corner accents",
            ObjectStyle.OpenBookcase => "open back, equal shelves",
            ObjectStyle.GridBookcase => "cube compartments, full back",
            ObjectStyle.LadderBookcase => "leaning sides, stepped shelves",
            ObjectStyle.DrawerBookcase => "low drawers, open upper shelves",
            ObjectStyle.AsymmetricBookcase => "offset dividers, mixed shelf heights",
            ObjectStyle.DrumShade => "drum shade, enclosed diffuser",
            ObjectStyle.ConeShade => "tapered shade, open underside",
            ObjectStyle.GlobeShade => "opal globe, collar mount",
            ObjectStyle.PleatedShade => "pleated shade, rolled rim",
            ObjectStyle.CageShade => "open cage, exposed bulb",
            ObjectStyle.CylinderPlanter => "straight ceramic pot, saucer",
            ObjectStyle.TaperedPlanter => "tapered pot, rolled rim",
            ObjectStyle.BowlPlanter => "low bowl, raised foot",
            ObjectStyle.RaisedPlanter => "raised planter, open frame",
            ObjectStyle.WovenPlanter => "woven basket, banded rim",
            ObjectStyle.SlimScreen => "edge-to-edge screen, slim bezel",
            ObjectStyle.FramedScreen => "picture-frame bezel, matte inset",
            ObjectStyle.SoundbarScreen => "raised screen, integrated soundbar",
            ObjectStyle.RecessedScreen => "deep surround, recessed screen",
            ObjectStyle.BacklitScreen => "floating screen, light halo",
            ObjectStyle.PipedCushion => "piped edges, single cushion",
            ObjectStyle.TuftedCushion => "button tufting, deep seams",
            ObjectStyle.ChanneledCushion => "channel quilting, segmented top",
            ObjectStyle.LayeredCushion => "stacked pads, contrast band",
            ObjectStyle.BoxedCushion => "boxed edges, stitched corners",
            ObjectStyle.SpindleChair => "spindle back, open sides",
            ObjectStyle.SlatChair => "slatted back, shaped seat",
            ObjectStyle.ShellChair => "wraparound shell, tapered legs",
            ObjectStyle.UpholsteredChair => "padded back, cushioned seat",
            ObjectStyle.ArmChair => "open arms, framed back",
            ObjectStyle.MantelFire => "deep mantel, inset firebox",
            ObjectStyle.LinearFire => "wide firebox, flush surround",
            ObjectStyle.StoveFire => "glazed stove, raised feet",
            ObjectStyle.HearthFire => "raised hearth, framed opening",
            ObjectStyle.ArchedFire => "arched firebox, projecting shelf",
            ObjectStyle.OpenBasket => "open weave, side handles",
            ObjectStyle.LiddedBasket => "fitted lid, loop handle",
            ObjectStyle.WireBasket => "open wire frame, raised rim",
            ObjectStyle.HandledBasket => "solid weave, tall handles",
            ObjectStyle.LinedBasket => "fabric lining, folded rim",
            ObjectStyle.PictureWindow => "unbroken pane, narrow frame",
            ObjectStyle.CasementWindow => "paired casements, center mullion",
            ObjectStyle.SashWindow => "double sash, meeting rail",
            ObjectStyle.GridWindow => "divided panes, deep rails",
            ObjectStyle.TransomWindow => "upper transom, wide lower panes",
            ObjectStyle.FlushDoor => "flush slab, lever handle",
            ObjectStyle.ShakerDoor => "two inset panels, square rails",
            ObjectStyle.GlazedDoor => "glazed upper panel, solid base",
            ObjectStyle.PlankDoor => "vertical boards, pull handle",
            ObjectStyle.ThreePanelDoor => "three stacked panels, stepped trim",
            ObjectStyle.FlushReveal => "flush reveal, narrow edge",
            ObjectStyle.DeepReveal => "deep reveal, broad casing",
            ObjectStyle.BeadedReveal => "stepped casing, inner bead",
            ObjectStyle.LinedReveal => "contrast lining, squared edges",
            ObjectStyle.PilasterReveal => "side pilasters, raised cap",
            ObjectStyle.SlimFrame => "thin frame, full-size face",
            ObjectStyle.MattedFrame => "wide mat, narrow outer frame",
            ObjectStyle.BeveledFrame => "beveled surround, inset face",
            ObjectStyle.DoubleFrame => "double frame, contrasting inner rim",
            ObjectStyle.GalleryFrame => "deep gallery frame, floated face",
            ObjectStyle.FloatingShelf => "floating slab, hidden mount",
            ObjectStyle.BracketShelf => "visible brackets, solid shelf",
            ObjectStyle.BoxShelf => "box frame, deep ledge",
            ObjectStyle.RailShelf => "raised front rail, shallow ledge",
            ObjectStyle.TierShelf => "two tiers, open sides",
            ObjectStyle.ColumnRadiator => "round columns, exposed headers",
            ObjectStyle.PanelRadiator => "flat panel, narrow ribs",
            ObjectStyle.TubeRadiator => "horizontal tubes, open gaps",
            ObjectStyle.FinRadiator => "vertical fins, recessed frame",
            ObjectStyle.CoverRadiator => "slatted cover, top ledge",
            ObjectStyle.MinimalClock => "plain dial, baton hands",
            ObjectStyle.StationClock => "bold hour marks, raised rim",
            ObjectStyle.RomanClock => "roman numerals, stepped bezel",
            ObjectStyle.SquareClock => "square surround, inset round dial",
            ObjectStyle.PendulumClock => "lower pendulum, raised dial",
            ObjectStyle.PlainNiche => "flush lip, open recess",
            ObjectStyle.LinedNiche => "contrast lining, deep edge",
            ObjectStyle.SingleNiche => "one shelf, open lower bay",
            ObjectStyle.TierNiche => "three levels, inset ledges",
            ObjectStyle.LitNiche => "concealed upper light, stepped edge",
            ObjectStyle.SlotVent => "single outlet, flush front",
            ObjectStyle.LouverVent => "open louvers, projecting grille",
            ObjectStyle.PanelVent => "split fascia, lower outlet",
            ObjectStyle.PerforatedVent => "perforated grille, solid sides",
            ObjectStyle.LinearVent => "wide linear outlet, contrasting trim",
            ObjectStyle.TrimlessSpot => "trimless aperture, recessed lens",
            ObjectStyle.ReflectorSpot => "deep reflector, ring trim",
            ObjectStyle.BaffleSpot => "ribbed baffle, recessed lens",
            ObjectStyle.AdjustableSpot => "tilting head, open ring",
            ObjectStyle.DiffusedSpot => "flush diffuser, broad bezel",
            ObjectStyle.CylinderTrack => "cylinder heads, slim rail",
            ObjectStyle.GlobeTrack => "globe heads, individual collars",
            ObjectStyle.ConeTrack => "cone shades, swiveling stems",
            ObjectStyle.BarTrack => "linear diffuser, low rail",
            ObjectStyle.BoxTrack => "square heads, adjustable mounts",
            ObjectStyle.SmoothColumn => "smooth shaft, flush ends",
            ObjectStyle.FlutedColumn => "fluted shaft, raised base",
            ObjectStyle.PaneledColumn => "inset panels, capped top",
            ObjectStyle.BandedColumn => "segmented shaft, raised bands",
            ObjectStyle.TaperedColumn => "tapered shaft, projecting plinth",
            ObjectStyle.SlabBarFront => "flat slab fronts with long bar pulls",
            ObjectStyle.ShakerKnobFront => "Shaker fronts with round knobs",
            ObjectStyle.FlutedEdgeFront => "vertically fluted fronts with edge pulls",
            ObjectStyle.HandlelessFront => "flat slab fronts with recessed finger channels",
            ObjectStyle.ShakerCupFront => "Shaker fronts with cup pulls",
            ObjectStyle.GooseneckSink => "a tall gooseneck tap and a slim basin rim",
            ObjectStyle.BridgeSink => "a bridge tap with two separate handles",
            ObjectStyle.PullDownSink => "a pull-down tap with a spray head",
            ObjectStyle.DrainboardSink => "a grooved side drainboard and a gooseneck tap",
            ObjectStyle.WorkstationSink => "a workstation sink with a narrow integrated ledge and pull-down tap",
            ObjectStyle.LegFrameIsland => "four substantial square legs supporting a shallow apron and an open base",
            ObjectStyle.WaterfallIsland => "worktop waterfall panels down both ends and enclosed storage",
            ObjectStyle.DisplayShelfIsland => "two open display tiers between solid end panels",
            ObjectStyle.DrawerIsland => "stacked drawers and a recessed plinth",
            ObjectStyle.SeatingIsland => "a deep seating overhang with open knee space and storage behind",
            ObjectStyle.BarFridge => "straight projecting bar handles",
            ObjectStyle.PocketFridge => "recessed pocket handles integrated into the door edges",
            ObjectStyle.RetroFridge => "rounded door edges and curved chrome latch handles",
            ObjectStyle.DisplayFridge => "a small flush display and discreet edge pulls",
            ObjectStyle.PanelFridge => "framed door panels with round knobs",
            ObjectStyle.GasCooker => "gas burners under separate cast grates",
            ObjectStyle.InductionCooker => "a flat dark induction-glass top with thin zone markings",
            ObjectStyle.RadiantCooker => "a smooth radiant ceramic top with concentric heating rings",
            ObjectStyle.FlexZoneCooker => "an induction-glass top with a long linked cooking zone beside the round zones",
            ObjectStyle.SolidPlateCooker => "raised solid electric hotplates",
            ObjectStyle.HiddenControlDishwasher => "a continuous dishwasher front with concealed top controls",
            ObjectStyle.VisibleControlDishwasher => "a visible upper control strip with a recessed horizontal handle",
            ObjectStyle.BarPullDishwasher => "a tubular handle spanning the upper half of the dishwasher door",
            ObjectStyle.PocketDishwasher => "a wide pocket grip recessed in the otherwise continuous door",
            ObjectStyle.FramedDishwasher => "a framed dishwasher door with a short centered handle",
            ObjectStyle.ChimneyHood => "a tapered canopy below a narrow vertical chimney",
            ObjectStyle.PyramidHood => "a four-sided pyramidal canopy with a broad lower intake",
            ObjectStyle.AngledHood => "an angled extractor panel with an intake under its lower edge",
            ObjectStyle.BoxHood => "a rectangular chimney over a broad box-shaped canopy",
            ObjectStyle.IntegratedHood => "a full-width housing with a flush underside extractor and a shallow projecting fascia",
            ObjectStyle.SingleSlabBacksplash => "one continuous thin-edged stone slab",
            ObjectStyle.BorderedSlabBacksplash => "one stone panel within a raised perimeter border",
            ObjectStyle.JointedSlabBacksplash => "two face-aligned stone slabs meeting at one vertical seam",
            ObjectStyle.LedgeSlabBacksplash => "a continuous stone slab with a narrow top display ledge",
            ObjectStyle.TrimmedSlabBacksplash => "a stone slab with narrow contrasting metal edge channels",
            ObjectStyle.FourPostTable => "four straight legs and a slim apron under the top",
            ObjectStyle.SledTable => "a slab top on two open metal sled frames",
            ObjectStyle.TwinPedestalTable => "two pedestal columns on wide feet",
            ObjectStyle.CaneBackChair => "a framed back with a woven cane insert",
            ObjectStyle.FourLegStool => "four tapered legs and a low foot rail",
            ObjectStyle.SledStool => "two open metal sled frames and a low footrest",
            ObjectStyle.PedestalStool => "one central pedestal, a round base and a circular footrest",
            ObjectStyle.TripodStool => "three splayed wooden legs with cross braces",
            ObjectStyle.BoxFrameStool => "a square metal frame with a wraparound footrest",
            ObjectStyle.PedalBin => "a hinged lid with a foot pedal",
            ObjectStyle.SwingLidBin => "a domed lid with a visible swing flap",
            ObjectStyle.OpenTopBin => "an open top and wide continuous rim",
            ObjectStyle.TouchLidBin => "a flush flat lid with a front push catch",
            ObjectStyle.SensorBin => "a raised automatic lid and a visible sensor panel",
            ObjectStyle.SideFrameShelf => "open shelves carried by slim metal side frames",
            ObjectStyle.OpenLegBench => "a padded seat over visible timber legs",
            ObjectStyle.DrawerBench => "a padded seat over integrated pull-out drawers",
            ObjectStyle.CubbyBench => "a padded seat over open divided storage cubbies",
            ObjectStyle.ChannelBench => "a parallel-channel seat above solid end panels",
            ObjectStyle.LiftTopBench => "a padded lift-up seat over enclosed storage with a visible front finger pull",
            ObjectStyle.OpenTierTrolley => "open storage tiers on caster wheels",
            ObjectStyle.DrawerTrolley => "a full-width drawer and an open lower tier on caster wheels",
            ObjectStyle.BasketTrolley => "open wire basket drawers carried by a slim rolling frame",
            ObjectStyle.RailTrolley => "tray shelves with raised edges and a side push handle on a rolling frame",
            ObjectStyle.CupboardTrolley => "a single framed cupboard below the work surface on caster wheels",
            ObjectStyle.PanelBed => "a framed timber panel headboard and a low matching foot rail",
            ObjectStyle.SpindleBed => "an open headboard with evenly spaced vertical spindles and exposed feet",
            ObjectStyle.ChannelBed => "a padded base and a headboard with tall vertical upholstered channels",
            ObjectStyle.WingbackBed => "an upholstered headboard with forward-projecting wings at both sides",
            ObjectStyle.DrawerBed => "a low plinth base with visible under-bed drawers along both sides",
            ObjectStyle.PanelWardrobe => "hinged doors with recessed Shaker panels and round knobs",
            ObjectStyle.MirrorWardrobe => "overlapping wardrobe doors on sliding tracks with full-height mirror panels",
            ObjectStyle.FlutedWardrobe => "vertically fluted full-height doors with long metal pulls",
            ObjectStyle.OpenWardrobe => "an open front with a clothes rail and a separate bay of stacked shelves",
            ObjectStyle.SlabWardrobe => "overlapping flat slab doors on sliding tracks with narrow recessed pulls",
            ObjectStyle.OpenNightstand => "an open bedside shelf with slim visible supports",
            ObjectStyle.DrawerNightstand => "one bedside drawer above an open lower shelf",
            ObjectStyle.DoubleNightstand => "two stacked bedside drawers with visible pulls",
            ObjectStyle.FlutedNightstand => "an enclosed fluted front on a recessed plinth",
            ObjectStyle.PedestalNightstand => "a shallow lipped tray top on a single pedestal with a broad foot",
            ObjectStyle.FramedDrawers => "stacked framed drawer fronts with round knobs",
            ObjectStyle.HandlelessDrawers => "flush drawer fronts divided by dark recessed finger-pull gaps",
            ObjectStyle.FlutedDrawers => "vertically fluted drawer fronts with metal bar pulls",
            ObjectStyle.SplitDrawers => "two small drawers across the top above full-width drawers",
            ObjectStyle.ShelfDrawers => "a full-width open shelf above stacked lower drawers",
            ObjectStyle.WritingDesk => "a thin writing surface on four tapered legs with open knee space",
            ObjectStyle.PedestalDesk => "a stack of drawers at one end and exposed legs at the other",
            ObjectStyle.TwinDrawerDesk => "two shallow drawers below the top with open space underneath",
            ObjectStyle.ShelfDesk => "open storage shelves at one end of the tabletop",
            ObjectStyle.TrestleDesk => "two open splayed trestles joined by a horizontal cross brace",
            ObjectStyle.SlatHeadboard => "evenly spaced vertical wood slats with shallow shadow gaps",
            ObjectStyle.WideChannelHeadboard => "wide padded vertical channels across the wall panel",
            ObjectStyle.GridHeadboard => "a stitched grid of raised square upholstery panels",
            ObjectStyle.FrameHeadboard => "three framed rectangular panels with recessed centers",
            ObjectStyle.PlankHeadboard => "horizontal wood boards with staggered visible joints",
            ObjectStyle.TaskSwivel => "a rectangular mesh back, adjustable armrests and a five-star caster base",
            ObjectStyle.ShellSwivel when item.Label == "black mesh office chair with armrests" => "a mesh back, slim armrests and a five-star caster base",
            ObjectStyle.ShellSwivel => "a curved molded seat shell without arms on a five-star caster base",
            ObjectStyle.PaddedSwivel => "a padded high back and loop armrests above a five-star caster base",
            ObjectStyle.HeadrestSwivel => "a split lumbar back and separate headrest on a five-star caster base",
            ObjectStyle.LowSwivel => "a low wraparound upholstered barrel back on a central swivel base",
            ObjectStyle.ClawfootTub => "a rolled-rim oval tub raised on four metal claw feet",
            ObjectStyle.SlipperTub => "one raised, curved slipper end rising above the rim",
            ObjectStyle.PanelledTub => "a rectangular tub with three framed panels along its front apron",
            ObjectStyle.SquareRimTub => "a rectangular freestanding shell with straight sides and a very thin rim",
            ObjectStyle.SlattedTub => "an oval tub with a wooden rim and a skirt of vertical timber slats",
            ObjectStyle.LinearDrainTray => "a flat floor with a long slot drain along its back edge",
            ObjectStyle.CentreDrainTray => "a raised rounded rim around a round drain in the middle",
            ObjectStyle.SlattedTray => "a deck of wooden slats set inside the tray's rim",
            ObjectStyle.RidgedTray => "parallel raised anti-slip ridges and a drain strip at the back",
            ObjectStyle.RaisedLipTray => "a wide raised lip and a square drain in the back corner",
            ObjectStyle.FramelessGlass => "frameless clear glass with small metal clamps, a handle and a top brace bar",
            ObjectStyle.GridGlass => "a slim black frame dividing the glass into a grid of rectangles",
            ObjectStyle.FramedGlass => "a slim metal frame around the edges of each glass pane",
            ObjectStyle.ReededGlass => "vertically reeded fluted glass under a metal top rail",
            ObjectStyle.RainHeadGlass => "frameless glass with a large round rain shower head on a riser rail",
            ObjectStyle.CloseCoupledToilet when item.Label == "wall-hung toilet" => "a tapered wall-hung pan with no visible cistern",
            ObjectStyle.SlimSeatToilet when item.Label == "wall-hung toilet" => "a thin seat above a dark shadow gap and no visible cistern",
            ObjectStyle.SlattedStool when item.Label == "step stool" => "two treads with grooves along the top one",
            ObjectStyle.BlockStool when item.Label == "step stool" => "two treads on solid side panels",
            ObjectStyle.WireLegStool when item.Label == "step stool" => "two treads on slim metal legs",
            ObjectStyle.ShelfStool when item.Label == "step stool" => "two treads on legs joined by side braces",
            ObjectStyle.SaddleStool when item.Label == "step stool" => "two treads with a dark non-slip grip pad on top",
            ObjectStyle.CloseCoupledToilet => "a visible cistern with an overhanging lid and a side flush lever",
            ObjectStyle.SkirtedToilet => "smooth enclosed skirted sides that hide the pipework",
            ObjectStyle.SquareToilet => "a squared pan and seat with softly rounded corners",
            ObjectStyle.SlimSeatToilet => "a thin seat above a dark shadow gap, with a shallow cistern",
            ObjectStyle.SmartToilet => "an electric bidet seat with a raised rear housing and a side control arm",
            ObjectStyle.DrawerVanity => "two wide stacked drawers with long metal bar pulls",
            ObjectStyle.FramedVanity => "framed shaker doors with round metal knobs",
            ObjectStyle.ReededVanity => "a front of rounded vertical reeding with slim edge pulls",
            ObjectStyle.OpenShelfVanity => "a shallow drawer over an open lower shelf holding a folded towel, on square legs",
            ObjectStyle.FloatingVanity => "a shallow handleless drawer unit hung clear of the floor",
            ObjectStyle.RoundRungRail => "evenly spaced straight round rungs and a folded towel",
            ObjectStyle.CurvedRungRail => "rungs bowing forward in a curve and a folded towel",
            ObjectStyle.FlatBarRail => "flat rectangular bars in groups of three with gaps between, and a folded towel",
            ObjectStyle.FlatPanelRail => "a smooth flat panel with one metal towel bar across it",
            ObjectStyle.UprightTubeRail => "a row of vertical tubes joined at top and bottom with a towel over the top",
            ObjectStyle.RoundRungLadder => "straight sides and round rungs with a draped towel",
            ObjectStyle.TaperedLadder => "sides tapering to a narrow top with a draped towel",
            ObjectStyle.ShelfLadder => "small flat shelves holding rolled towels between its rungs",
            ObjectStyle.SlatLadder => "wide flat slat steps and a draped towel",
            ObjectStyle.HookLadder => "slim metal rungs with small hanging hooks and a draped towel",
            ObjectStyle.TwinMirrorCabinet => "two flush full-height mirror doors",
            ObjectStyle.TripleMirrorCabinet => "three flush mirror doors side by side",
            ObjectStyle.NicheMirrorCabinet => "mirror doors above an open shelf with small bottles",
            ObjectStyle.FramedMirrorCabinet => "a wide frame, small handles and a projecting top cornice",
            ObjectStyle.ArchedMirrorCabinet => "two tall arched mirror doors with rounded tops",
            ObjectStyle.ChromeDoorWasher => "a round glass door in a chrome ring below a dial control panel",
            ObjectStyle.DarkDoorWasher => "an extra-large round door with a thick black ring",
            ObjectStyle.TouchPanelWasher => "a full-width black touch control panel with a display above its round door",
            ObjectStyle.PedestalWasher => "a storage drawer pedestal built into its base",
            ObjectStyle.IntegratedWasher => "a plain furniture door with a bar handle hiding the machine",
            ObjectStyle.SlattedStool => "a seat of separate parallel slats on four legs",
            ObjectStyle.BlockStool => "a solid sculpted one-piece form with no separate legs",
            ObjectStyle.WireLegStool => "a flat seat on slim black hairpin wire legs",
            ObjectStyle.ShelfStool => "a lower shelf holding a folded towel between its legs",
            ObjectStyle.SaddleStool => "a curved saddle seat on two flat side supports",
            ObjectStyle.TrayHighChair when item.Label == "booster seat on a chair" => "a booster seat with a padded back and a white tray strapped on a dining chair",
            ObjectStyle.StepHighChair when item.Label == "booster seat on a chair" => "a low-backed wooden booster with a guard bar on a dining chair",
            ObjectStyle.SlattedHighChair when item.Label == "booster seat on a chair" => "a spindle-backed wooden booster with a wooden tray on a dining chair",
            ObjectStyle.PedestalHighChair when item.Label == "booster seat on a chair" => "a rounded moulded booster with a tray on a dining chair",
            ObjectStyle.FoldingHighChair when item.Label == "booster seat on a chair" => "a padded booster with armrests and a tray on a dining chair",
            ObjectStyle.FramedGlassDisplay => "framed clear glass doors showing shelves of glassware",
            ObjectStyle.MetalGlassDisplay => "a slim black metal frame with glass on its front and sides and glass shelves",
            ObjectStyle.OpenDisplay => "open shelves without doors, divided down the middle, holding glassware",
            ObjectStyle.ArchedDisplay => "tall glass doors with arched tops over shelves of glassware",
            ObjectStyle.ReededGlassDisplay => "vertically reeded glass doors in a slim frame",
            ObjectStyle.GlazedHutch => "an upper cabinet with framed glass doors above the buffet top",
            ObjectStyle.PlateRackHutch => "an open upper rack with plates standing on edge behind slim rails",
            ObjectStyle.ArchedHutch => "arched glass doors in the upper cabinet",
            ObjectStyle.CrossBarHutch => "upper glass doors each crossed by two diagonal bars",
            ObjectStyle.OpenShelfHutch => "open shelves carried by two slim black metal posts above the buffet top",
            ObjectStyle.FlapBar => "a drop-down serving flap open in front of a row of bottles, above two closed doors",
            ObjectStyle.GlassDoorBar => "framed glass doors showing bottles inside",
            ObjectStyle.ReededBar => "doors of rounded vertical reeding with slim edge pulls",
            ObjectStyle.OpenShelfBar => "open shelves with bottles and wine glasses hanging upside down from the top",
            ObjectStyle.ArchedBar => "glass doors with arched tops showing bottles inside",
            ObjectStyle.CubbyWineRack => "a grid of square cubbies each holding one bottle lying down",
            ObjectStyle.LatticeWineRack => "a diagonal diamond lattice with bottles lying in it",
            ObjectStyle.LayeredWineRack => "tiers of two slim rails carrying rows of bottles lying down",
            ObjectStyle.GlassDoorWineRack => "one tall black-framed glass door over rows of bottles lying down",
            ObjectStyle.DrawerWineRack => "square bottle cubbies above one wide drawer",
            ObjectStyle.TrayHighChair => "a tall padded back, armrests, a white tray and four splayed legs",
            ObjectStyle.StepHighChair => "two slanted side rails with a seat board, a footrest board and a guard bar",
            ObjectStyle.SlattedHighChair => "a spindle back, a wooden tray and splayed legs joined by rails",
            ObjectStyle.PedestalHighChair => "a rounded seat on a single metal column with a round base",
            ObjectStyle.FoldingHighChair => "slim crossed metal folding legs under a seat with a tray",
            ObjectStyle.TripodPlantStand => "a plant on a round stand with three splayed legs",
            ObjectStyle.FramePlantStand => "a plant on a square black metal frame stand",
            ObjectStyle.ColumnPlantStand => "a plant on a pale stone column with a wide foot and top",
            ObjectStyle.BlockPlantStand => "a plant on a solid square plinth",
            ObjectStyle.RingPlantStand => "a plant held in a stand of slim gold hoops and rods",
            ObjectStyle.LiftColumnDesk => "two telescopic black lifting columns on long flat feet and a control paddle",
            ObjectStyle.CFrameDesk => "a black C-frame with its two lifting columns set at the back, leaving the front open",
            ObjectStyle.FourLegStandingDesk => "four straight square black legs and a rear crossbar",
            ObjectStyle.DrawerStandingDesk => "a slim drawer under the top between two lifting columns",
            ObjectStyle.RiserStandingDesk => "a raised shelf along the back of the top above two lifting columns",
            ObjectStyle.BarPullFile => "flat drawer fronts with straight metal bar pulls on a low plinth",
            ObjectStyle.LabelHolderFile => "a metal label holder and a rounded pull on every drawer",
            ObjectStyle.RecessedPullFile => "flush drawer fronts with long dark recessed grips and no handles",
            ObjectStyle.WoodTopFile => "a wooden top, round wooden knobs and short splayed wooden legs",
            ObjectStyle.CasterFile => "long black bar pulls on four caster wheels",
            ObjectStyle.OakFramePinboard => "a wide oak frame around the cork",
            ObjectStyle.AluminiumPinboard => "a slim aluminium frame around the cork",
            ObjectStyle.FramelessPinboard => "a bare frameless cork panel",
            ObjectStyle.TilePinboard => "six separate frameless cork tiles in two rows of three",
            ObjectStyle.ArchedPinboard => "an arched top in a wooden frame",
            ObjectStyle.TrayWhiteboard => "a slim aluminium frame and a pen tray along the bottom",
            ObjectStyle.FramelessWhiteboard => "a bare frameless writing surface",
            ObjectStyle.WoodFrameWhiteboard => "a wide wooden frame with a wooden pen ledge",
            ObjectStyle.BlackFrameWhiteboard => "a black frame around the writing surface",
            ObjectStyle.StandoffWhiteboard => "a frameless panel held off the wall by four round metal standoffs",
            ObjectStyle.PanelScreen => "three hinged upholstered panels in dark frames, standing in a zigzag",
            ObjectStyle.SlatScreen => "three hinged frames filled with angled horizontal louvre slats, standing in a zigzag",
            ObjectStyle.ShojiScreen => "three hinged shoji panels of pale paper behind a slim wooden grid, standing in a zigzag",
            ObjectStyle.CaneScreen => "three hinged frames with woven cane above a solid lower panel, standing in a zigzag",
            ObjectStyle.ArchedScreen => "three hinged arch-topped panels, standing in a zigzag",
            ObjectStyle.CubeDivider => "an open grid of cube compartments with no back, holding a few books",
            ObjectStyle.StaggeredDivider => "open shelves with no back and uprights that alternate from shelf to shelf",
            ObjectStyle.MetalFrameDivider => "open shelves with no back or dividers on a slim black metal frame",
            ObjectStyle.CupboardDivider => "a closed two-door cupboard below open shelves with no back",
            ObjectStyle.ArchedDivider => "open shelves with no back under a rounded arched top",
            ObjectStyle.GrassPlanterDivider => "a plain rounded planter trough with tall leafy plants growing straight from its soil, no separate pots",
            ObjectStyle.TrellisPlanterDivider => "a planter trough with plants growing from its soil in front of an upright square trellis, no separate pots",
            ObjectStyle.FramePlanterDivider => "a planter trough of soil and plants raised on a slim black metal frame, no separate pots",
            ObjectStyle.LeggedPlanterDivider => "a planter trough of soil and plants on four short splayed wooden legs, no separate pots",
            ObjectStyle.TieredPlanterDivider => "two stepped planter troughs, the back one taller, plants growing from their soil, no separate pots",
            ObjectStyle.BracketWallShelves => "three long boards on black angle brackets",
            ObjectStyle.CubeWallShelves => "four open square box shelves in a two by two block",
            ObjectStyle.StaggeredWallShelves => "three shorter floating boards staggered left and right",
            ObjectStyle.MetalFrameWallShelves => "three boards held between black metal side frames",
            ObjectStyle.PipeWallShelves => "three boards carried on black industrial pipe fittings",
            ObjectStyle.TimberLadderShelf => "two leaning side rails with open boards that get shallower towards the top",
            ObjectStyle.MetalLadderShelf => "slim black metal leaning rails carrying wooden boards",
            ObjectStyle.DrawerLadderShelf => "leaning rails with a drawer in the lowest shelf",
            ObjectStyle.DeskLadderShelf => "leaning rails with one extra-deep middle board used as a small desk",
            ObjectStyle.BoxLadderShelf => "box shelves with raised edges between upright back rails and leaning front rails",
            ObjectStyle.LadderBunk => "open slatted guard rails",
            ObjectStyle.PanelBunk => "solid panel guards around the beds",
            ObjectStyle.HouseBunk => "a pitched house-shaped roof frame over the top",
            ObjectStyle.MetalBunk => "a slim black metal tube frame",
            ObjectStyle.CurtainBunk => "gathered fabric curtains at the head and foot of the open side",
            ObjectStyle.SlattedCrib => "round spindles on all four sides",
            ObjectStyle.PanelEndCrib => "solid flat end panels and spindle sides",
            ObjectStyle.RoundedCrib => "big rounded end boards and spindle sides",
            ObjectStyle.ClearSideCrib => "clear acrylic side panels",
            ObjectStyle.RockerCrib => "curved wooden rockers underneath",
            ObjectStyle.LidChest => "a wooden lid and one front handle",
            ObjectStyle.HandHoleChest => "rounded corners and two dark hand holes in the front",
            ObjectStyle.PanelledChest => "two framed front panels under a wooden lid",
            ObjectStyle.CushionChest => "a thick blue seat cushion as its lid",
            ObjectStyle.OpenFrontChest => "an open top, a low front and a middle divider",
            ObjectStyle.BinGridUnit => "nine coloured pull-out bins in a three by three frame",
            ObjectStyle.SlopedBinUnit => "three rows of tilted coloured bins between two side panels",
            ObjectStyle.DoorToyUnit => "two rows of small cupboard doors under an open top row",
            ObjectStyle.DrawerToyUnit => "nine coloured drawer fronts with white pulls",
            ObjectStyle.OpenShelfToyUnit => "nine open cubbies",
            ObjectStyle.PearBeanbag => "a slouched pear shape with a raised back",
            ObjectStyle.PuffBeanbag => "a round puffed pouf shape",
            ObjectStyle.ChairBeanbag => "a beanbag chair shape with a back and two padded arms",
            ObjectStyle.CubeBeanbag => "a soft cube shape with two piped seams",
            ObjectStyle.PanelledBeanbag => "a round shape in alternating colored and white panels",
            ObjectStyle.RoundLegPlayTable => "splayed round wooden legs",
            ObjectStyle.PanelSidePlayTable => "two solid side panels and a middle rail",
            ObjectStyle.DrawerPlayTable => "a blue drawer under the top",
            ObjectStyle.PedestalPlayTable => "one central wooden column on a round foot",
            ObjectStyle.RimTrayPlayTable => "a raised wooden rim around the top",
            ObjectStyle.PlainTent => "plain fabric and a simple door opening",
            ObjectStyle.StripedTent => "blue stripes on the fabric",
            ObjectStyle.ScallopTent => "a scalloped fabric trim across the front",
            ObjectStyle.WindowTent => "round framed windows beside or above the door",
            ObjectStyle.PompomTent => "coloured pompoms on top and by the door",
            ObjectStyle.LedgeBookRack => "three stepped front-facing ledges between rounded side panels",
            ObjectStyle.SlingBookRack => "three front-facing fabric slings on wooden rods",
            ObjectStyle.BinBaseBookRack => "two book ledges above two pull-out bins",
            ObjectStyle.HouseBookRack => "book ledges under a pitched house-shaped frame",
            ObjectStyle.SideFrameBookRack => "book ledges between slim wooden A-frame sides",
            ObjectStyle.FabricBinCubes => "coloured fabric bins in every other cube",
            ObjectStyle.WickerBinCubes => "woven wicker baskets in the cubes",
            ObjectStyle.BottomBinCubes => "a bottom row of coloured fabric bins under open cubes",
            ObjectStyle.DoorBinCubes => "a bottom row of white doors under bins and open cubes",
            ObjectStyle.LeggedBinCubes => "short splayed wooden legs and coloured bins",
            ObjectStyle.BranchTreeShelf => "angled branches carrying small shelves",
            ObjectStyle.StaggeredTreeShelf => "shelves alternating left and right up the trunk",
            ObjectStyle.TriangleTreeShelf => "shelves narrowing upwards into a triangular fir tree outline",
            ObjectStyle.BoxTreeShelf => "paired shelves with upright ends along the trunk",
            ObjectStyle.PotTreeShelf => "paired shelves on a trunk standing in a coral pot",
            ObjectStyle.StarStickers => "scattered five-pointed star stickers",
            ObjectStyle.RainbowStickers => "one large rainbow of four arches",
            ObjectStyle.BalloonStickers => "coloured balloons with strings",
            ObjectStyle.CloudStickers => "scattered cloud stickers",
            ObjectStyle.DotStickers => "scattered coloured dots",
            ObjectStyle.RulerChart => "a plain ruler board with black measuring marks",
            ObjectStyle.ArrowChart => "an arrow shape with a pointed top and measuring marks",
            ObjectStyle.GiraffeChart => "a yellow giraffe with brown spots, its neck carrying the measuring marks",
            ObjectStyle.TreeChart => "a trunk with measuring marks and a round green leafy top",
            ObjectStyle.RocketChart => "a rocket with a pointed nose, a round window and fins, with measuring marks",
            ObjectStyle.MountainMural => "a painted scene of mountains under a sun",
            ObjectStyle.ForestMural => "a painted row of pine trees",
            ObjectStyle.SpaceMural => "a painted night sky with planets, stars and a rocket",
            ObjectStyle.RainbowMural => "a painted rainbow resting on two clouds",
            ObjectStyle.WaveMural => "painted layered sea waves under a sun",
            ObjectStyle.LouvreShoe => "two louvred slatted doors on a recessed plinth",
            ObjectStyle.FramedShoe => "two framed panel doors on a recessed plinth",
            ObjectStyle.LeggedShoe => "two flat doors and splayed wooden legs",
            ObjectStyle.FlutedShoe => "two vertically fluted doors",
            ObjectStyle.ShelfShoe => "an open front with slanted shelves and metal stop rails",
            ObjectStyle.BarPullTilt => "two tilt-out flaps with long metal bar pulls",
            ObjectStyle.LeggedTilt => "two tilt-out flaps and round wooden legs",
            ObjectStyle.DrawerTopTilt => "a small drawer above two tilt-out flaps",
            ObjectStyle.SlatTilt => "two tilt-out flaps faced with upright wooden slats",
            ObjectStyle.CaneTilt => "two closed flush fronts with woven cane inserts",
            ObjectStyle.SplayedBench => "splayed round wooden legs",
            ObjectStyle.PanelSideBench => "two solid side panels",
            ObjectStyle.SlatSeatBench => "a seat of separate long slats on straight wooden legs",
            ObjectStyle.MetalBench => "a slim black metal frame",
            ObjectStyle.DrawerHallBench => "two shallow drawers under the seat",
            ObjectStyle.BoardHooks => "five black metal hooks on a wooden board",
            ObjectStyle.KnobHooks => "five round wooden knob pegs on a rail",
            ObjectStyle.DoubleHooks => "five double metal hooks, each with an upper and a lower prong",
            ObjectStyle.BarHooks => "five metal hooks hanging from a slim round rod",
            ObjectStyle.BlockHooks => "a flat panel with five wooden blocks that fold down as hooks, some folded out",
            ObjectStyle.PlankHookShelf => "a plank shelf on two short side supports above four hooks",
            ObjectStyle.SlatHookShelf => "a slatted shelf with a metal guard rail above four hooks",
            ObjectStyle.CubbyHookShelf => "a row of open cubbies under the shelf and four hooks below",
            ObjectStyle.BracketHookShelf => "a shelf on two black metal triangle brackets above four black hooks",
            ObjectStyle.MirrorHookShelf => "a mirror in the middle of its back panel with hooks at both sides",
            ObjectStyle.RoundPegRail => "six round wooden pegs angled slightly up",
            ObjectStyle.KnobPegRail => "six slim wooden pegs with ball ends",
            ObjectStyle.SquarePegRail => "six square wooden pegs",
            ObjectStyle.ScallopPegRail => "a scalloped lower edge and six round pegs",
            ObjectStyle.DiscPegRail => "six pegs ending in flat round wooden discs",
            ObjectStyle.PanelHallTree => "a solid panelled back",
            ObjectStyle.SlatHallTree => "a back of upright slats",
            ObjectStyle.MetalHallTree => "an open black metal frame with a wooden seat and lower shelf",
            ObjectStyle.MirrorHallTree => "a tall mirror set in its back",
            ObjectStyle.CubbyHallTree => "three open cubbies under the seat and an open back with a hook board",
            ObjectStyle.TubeClothesRail => "a straight round tube frame on two flat feet",
            ObjectStyle.AFrameClothesRail => "wooden A-frame ends",
            ObjectStyle.ShelfClothesRail => "a slatted wooden shelf at the bottom",
            ObjectStyle.ArchClothesRail => "an arched top above the hanging bar",
            ObjectStyle.DoubleClothesRail => "two hanging bars, one above the other",
            ObjectStyle.TripodCoatStand => "a wooden pole on three splayed feet with ball-tipped arms",
            ObjectStyle.DiscCoatStand => "a slim pole on a flat round black base with metal arms",
            ObjectStyle.BranchCoatStand => "pegs climbing the pole in a spiral like branches",
            ObjectStyle.CurvedCoatStand => "arms that reach out and turn sharply upward",
            ObjectStyle.CrossCoatStand => "a square post on a flat cross-shaped base with short metal pegs",
            ObjectStyle.DrumUmbrella => "a solid round drum with a metal band near the top",
            ObjectStyle.WireUmbrella => "an open frame of thin upright rods and two rings",
            ObjectStyle.SlottedUmbrella => "slotted sides between a solid top band and base",
            ObjectStyle.SquareFrameUmbrella => "an open square frame of thin bars",
            ObjectStyle.RibbedUmbrella => "a drum with close upright ribs",
            ObjectStyle.StraightCeramic => "a straight glazed cylinder shape",
            ObjectStyle.FlaredCeramic => "a glazed shape flaring wider towards the top",
            ObjectStyle.BandedCeramic => "a straight glazed cylinder with white horizontal bands",
            ObjectStyle.BellyCeramic => "a glazed vase shape with a rounded belly and narrower mouth",
            ObjectStyle.SquareCeramic => "a square glazed shape with softened corners",
            ObjectStyle.PanelLaundryShelves => "solid side panels and flat open shelves",
            ObjectStyle.SlatLaundryShelves => "slatted shelves on slim posts",
            ObjectStyle.MetalLaundryShelves => "a black metal frame with side braces and flat shelves",
            ObjectStyle.WireLaundryShelves => "open chrome wire shelves on round chrome posts",
            ObjectStyle.LadderLaundryShelves => "leaning ladder sides and shelves that get shallower towards the top",
            ObjectStyle.ConcertinaAirer => "folding concertina side arms carrying horizontal bars",
            ObjectStyle.FrameAirer => "one rectangular frame of horizontal bars tilted out from the wall at the top",
            ObjectStyle.LadderWallAirer => "a flat wooden ladder of round rungs fixed upright to the wall",
            ObjectStyle.RetractLineAirer => "a white retractable line case on the left and thin lines stretched to a metal bar on the right",
            ObjectStyle.FanAirer => "seven rods fanning upwards from one small wall hub",
            ObjectStyle.WingedAirer => "a flat middle rack, two raised fold-out wings and crossed legs",
            ObjectStyle.TowerAirer => "three flat drying shelves stacked between four upright posts",
            ObjectStyle.AFrameAirer => "an A-frame shape with bars down both sloping sides",
            ObjectStyle.FlatTopAirer => "one flat table-height rack of bars on crossed legs",
            ObjectStyle.ScissorAirer => "a tall scissor lattice of crossed struts carrying bars",
            ObjectStyle.ArchEndPulley => "black arched iron end brackets carrying four flat wooden laths, hung on cords",
            ObjectStyle.FlatEndPulley => "two flat wooden end boards joined by five round wooden rods, hung on cords",
            ObjectStyle.TubePulley => "a flat rectangular tube frame with bars, hung on cords",
            ObjectStyle.TwoTierPulley => "black end brackets with wooden rods on two levels, hung on cords",
            ObjectStyle.OvalPulley => "a flat oval hoop with three bars across it, hung on cords",
            ObjectStyle.XLegBoard => "a pointed nose and crossed metal tube legs",
            ObjectStyle.TBaseBoard => "a pointed nose on one thick central column with a flat H-shaped foot",
            ObjectStyle.WoodLegBoard => "a pointed nose and thick crossed wooden legs",
            ObjectStyle.ShelfBoard => "a pointed nose, crossed legs and a wire shelf between them",
            ObjectStyle.IronRestBoard => "a pointed nose, crossed legs and a wire iron rest extending from the square end",
            ObjectStyle.FlatDoorBoard => "a closed flat door with one small knob",
            ObjectStyle.ShakerDoorBoard => "a closed framed panel door with one small knob",
            ObjectStyle.MirrorDoorBoard => "a closed full-height mirrored door",
            ObjectStyle.SlatDoorBoard => "a closed door faced with vertical wooden slats",
            ObjectStyle.OpenNicheBoard => "an open niche with the white ironing board folded upright inside above a small shelf",
            ObjectStyle.PanelClosetRail => "solid side panels, flat shelves in one tall bay and a round chrome hanging rail under a top shelf in the other",
            ObjectStyle.PostClosetRail => "slim black steel posts, flat wooden shelves in one bay and a round black hanging rail in the other",
            ObjectStyle.WireClosetRail => "white-coated wire shelves on thin chrome posts in one bay and a chrome hanging rail in the other",
            ObjectStyle.TrackClosetRail => "no side panels: slotted black wall tracks with bracket-mounted wooden shelves in one bay and a rail on brackets in the other",
            ObjectStyle.RollingClosetRail => "a freestanding round chrome tube frame on four castors, wooden shelves in one bay and a chrome rail in the other",
            ObjectStyle.FlatDrawerIsland => "plain flat drawer fronts, each with a thin dark finger groove along its top edge and no handles",
            ObjectStyle.ShakerDrawerIsland => "framed panel drawer fronts, each with one small round knob",
            ObjectStyle.BarPullIsland => "plain flat drawer fronts, each with a long slim metal bar pull",
            ObjectStyle.OpenBayIsland => "two flat drawers on top with a knob each, over an open dark bay with a shelf",
            ObjectStyle.LeggedIsland => "one row of two shallow drawers with round knobs, on four slim tapered legs above a low shelf",
            ObjectStyle.SlantShoeShelves => "solid side panels and shelves that slope clearly downwards towards the front, each with a small front lip",
            ObjectStyle.CubbyShoeShelves => "a grid of open square cubbies, one pair of shoes each",
            ObjectStyle.SlatShoeShelves => "solid side panels and shelves of three separate wooden slats with gaps between",
            ObjectStyle.WireShoeShelves => "open chrome wire shelves on round chrome posts",
            ObjectStyle.RodShoeShelves => "a black steel frame with two slim parallel round rods per shelf for the shoes to rest on",
            _ => item.Style?.ToString().ToLowerInvariant(),
        };

        return item.Style is >= ObjectStyle.BenchSeat ? $"{name} with {style}" : style is null ? name : $"{style} {name}";
    }

    /// <summary>Keeps structural objects attached to their intended room surfaces, even without a preset.</summary>
    private static string? PlacementDetail(PlanItem item, double ceilingHeight)
    {
        var label = item.Label.ToLowerInvariant();

        return item.Shape switch
        {
            ItemShape.WallBox when label.Contains("slab", StringComparison.Ordinal) => B.Prompt.StoneWallDetail,
            ItemShape.WallBox when label.Contains("upper cabinet", StringComparison.Ordinal) ||
                label.Contains(" hood", StringComparison.Ordinal) || label.Contains("kitchen shel", StringComparison.Ordinal) => B.Prompt.WallMountDetail,
            ItemShape.Cylinder or ItemShape.Box when (label.EndsWith(" column", StringComparison.Ordinal) ||
                label.EndsWith(" pillar", StringComparison.Ordinal)) && Math.Abs(item.Height - ceilingHeight) <= 1 => B.Prompt.FullHeightColumnDetail,
            ItemShape.Plant when label == "herb pot" => B.Prompt.FloorPlanterDetail,
            ItemShape.CeilingLamp => B.Prompt.FlushCeilingContext,
            _ => null,
        };
    }

    /// <summary>Names visible construction details that were lost in the photo comparisons.</summary>
    /// <param name="item">The visible object with a selected construction preset.</param>
    /// <param name="frame">The shot's camera.</param>
    private static string? PresetDetail(PlanItem item, Frame frame)
    {
        if (item.Shape is ItemShape.Window && item.Label.Equals(B.Prompt.SlidingGlassDoor, StringComparison.OrdinalIgnoreCase))
        {
            return item.Style is ObjectStyle.TransomWindow ? B.Prompt.SliderTransomDetail : B.Prompt.SliderDetail;
        }

        if (item.Shape is ItemShape.WallBox && item.Label.Equals(B.Prompt.WallSconcePair, StringComparison.OrdinalIgnoreCase))
        {
            return B.Prompt.SconcePairDetail;
        }

        var label = item.Label.ToLowerInvariant();
        if (label == "cluster pendant light")
        {
            return B.Prompt.ClusterPendantDetail;
        }

        if (label == "swivel reading chair")
        {
            return B.Prompt.SwivelReadingDetail;
        }

        if (FurnitureFaceDetail(item) is { } face)
        {
            return face;
        }

        return item.Style switch
        {
            ObjectStyle.BoxFrameStool => B.Prompt.SquareStoolFrameDetail,
            ObjectStyle.BridgeSink => B.Prompt.BridgeTapDetail,
            ObjectStyle.WorkstationSink => B.Prompt.WorkstationSinkDetail,
            ObjectStyle.HandlelessFront when label.Contains("upper cabinet", StringComparison.Ordinal) => B.Prompt.UpperHandlelessDetail,
            ObjectStyle.HandlelessFront when item.Height > 120 && item.Wall is null => B.Prompt.TallHandlelessDetail,
            ObjectStyle.DrumShade when label == "starburst chandelier" => B.Prompt.StarburstDrumsDetail,
            ObjectStyle.DrumShade or ObjectStyle.ConeShade when item.Shape is ItemShape.CeilingLamp => B.Prompt.CircularFlushShadeDetail,
            ObjectStyle.DrumShade or ObjectStyle.ConeShade or ObjectStyle.PleatedShade when item.Shape is ItemShape.PendantLight => B.Prompt.OpaqueShadeDetail,
            ObjectStyle.GlobeShade => B.Prompt.OpalShadeDetail,
            ObjectStyle.TrimlessSpot => B.Prompt.TrimlessSpotDetail,
            ObjectStyle.FlutedWardrobe => B.Prompt.FlutedWardrobeDetail,
            ObjectStyle.ShakerDoor or ObjectStyle.PedestalDesk or ObjectStyle.SlabWardrobe => B.Prompt.KeepSurfaceColorDetail,
            ObjectStyle.BeveledFrame when label == "gallery wall of framed prints" => B.Prompt.BeveledGalleryDetail,
            ObjectStyle.CasementWindow when item.Form is ItemForm.Arched => B.Prompt.ArchedCasementDetail,
            ObjectStyle.SashWindow or ObjectStyle.TransomWindow when item.Form is ItemForm.Arched => B.Prompt.ArchedRailDetail,
            ObjectStyle.ChanneledCushion => B.Prompt.ChannelCushionDetail,
            ObjectStyle.DrawerMedia => B.Prompt.FullWidthDrawers,
            ObjectStyle.FloatingShelf when label == "floating shelf with books" => B.Prompt.SingleFloatingShelfDetail,
            ObjectStyle.TierShelf or ObjectStyle.FloatingShelf when label == "two floating shelves with books" || item.Style is ObjectStyle.TierShelf =>
                B.Prompt.OpenTierDetail(Cm(Math.Max(item.Height, Math.Min(B.Prompt.OpenTierMinHeight, item.Elevation + item.Height)) -
                    2 * Math.Min(item.Width, item.Height) * B.Prompt.OpenTierBoardShare)),
            ObjectStyle.PlainNiche or ObjectStyle.LinedNiche => B.Prompt.OpenNicheDetail,
            ObjectStyle.LinedBasket => B.Prompt.BasketLiningDetail,
            ObjectStyle.CageShade when item.Shape is ItemShape.Lamp => B.Prompt.SingleCageDetail,
            ObjectStyle.ChannelBack => B.Prompt.ChannelBackDetail,
            ObjectStyle.DiamondRug => B.Prompt.DiamondRugDetail,
            ObjectStyle.AsymmetricBookcase => ShowsFront(item, frame) ? B.Prompt.AsymmetricBookcaseDetail : B.Prompt.AsymmetricBookcaseSide,
            ObjectStyle.RaisedPlanter => B.Prompt.RaisedPlanterDetail,
            ObjectStyle.SoundbarScreen => B.Prompt.SoundbarScreenDetail,
            ObjectStyle.RomanClock => B.Prompt.RomanClockDetail,
            _ => null,
        };
    }

    /// <summary>Describes the face or closed panel state both in the room prompt and in the product's placement box.</summary>
    private static string? FurnitureFaceDetail(PlanItem item)
    {
        if (item.Worktop is not null && (item.Style is ObjectStyle.WaterfallIsland || item.Label.Equals("waterfall kitchen island", StringComparison.OrdinalIgnoreCase)))
        {
            return B.Prompt.WaterfallIslandDetail;
        }

        return item.Style is ObjectStyle.CaneTilt ? B.Prompt.ClosedCaneCabinet : null;
    }

    /// <summary>Whether the camera is in front of the furniture's front face.</summary>
    /// <param name="item">The standing object.</param>
    /// <param name="frame">The shot's camera.</param>
    private static bool ShowsFront(PlanItem item, Frame frame)
    {
        var turn = item.Rotation * Math.PI / 180;
        var dx = frame.Camera.X - item.X;
        var dy = frame.Camera.Y - item.Y;
        var forward = -dx * Math.Sin(turn) + dy * Math.Cos(turn);

        return forward > item.Depth / 2;
    }

    /// <summary>An object's color with its sheen and material, if any: "sage green (#A8B89A) satin-finish velvet".</summary>
    /// <param name="item">The object.</param>
    private static string Looks(PlanItem item)
    {
        var made = string.Join(" ", new[] { item.Sheen is { } sheen ? B.Prompt.SheenWords(sheen) : "", item.Material }.Where(s => s.Length > 0));

        return made.Length == 0 ? Color(item.Color) : $"{Color(item.Color)} {made}";
    }

    /// <summary>A color as words and its code, such as "sage green (#A8B89A)".</summary>
    /// <param name="color">The color.</param>
    internal static string Color(HexColor color)
    {
        return $"{ColorName(color)} ({color.Value})";
    }

    /// <summary>The nearest named color, such as "sage green".</summary>
    /// <param name="color">The color.</param>
    private static string ColorName(HexColor color)
    {
        var (r, g, b) = Rgb(color.Value);
        var name = B.ColorNames
            .MinBy(n =>
            {
                var (nr, ng, nb) = Rgb(n.Hex);

                return (r - nr) * (r - nr) + (g - ng) * (g - ng) + (b - nb) * (b - nb);
            })
            .Name;

        return name;
    }

    /// <summary>The red, green and blue of a #RRGGBB color.</summary>
    /// <param name="hex">The color.</param>
    private static (int R, int G, int B) Rgb(string hex)
    {
        var value = int.Parse(hex.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);

        return ((value >> 16) & 0xFF, (value >> 8) & 0xFF, value & 0xFF);
    }

    /// <summary>Centimetres as a whole number.</summary>
    /// <param name="centimetres">The length.</param>
    internal static string Cm(double centimetres)
    {
        return Math.Round(centimetres).ToString("0", CultureInfo.InvariantCulture);
    }

    /// <summary>A room type as the prompt names it: "living room", "walk-in closet" (see <see cref="B.RoomWords"/>).</summary>
    /// <param name="type">The room type.</param>
    public static string RoomWords(RoomType type)
    {
        return B.RoomWords.GetValueOrDefault(type) ?? Words(type.ToString());
    }

    /// <summary>An enum name as lower-case words: "LivingRoom" becomes "living room".</summary>
    /// <param name="name">The name.</param>
    /// <returns>The words.</returns>
    public static string Words(string name)
    {
        return CapitalLetter().Replace(name, " $1").Trim().ToLowerInvariant();
    }

    [GeneratedRegex("([A-Z])")]
    private static partial Regex CapitalLetter();

    /// <summary>A color's hex code after its name (see <see cref="B.Prompt.HexCode"/>).</summary>
    [GeneratedRegex(B.Prompt.TableNameShape, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex TableNameShape();

    [GeneratedRegex(B.Prompt.HexCode)]
    internal static partial Regex HexCode();

    /// <summary>How much of a thing the photo shows.</summary>
    /// <param name="Edges">The picture's edges that cut it (none when it is all in view), or null when it is out of view.</param>
    /// <param name="Hidden">Whether a wall of the room hides part of it from the camera.</param>
    private sealed record Seen(IReadOnlyList<string>? Edges, bool Hidden);

    /// <summary>
    /// How the plan is seen looking at the wall in view (the far wall), from the camera's place (<see cref="CameraPlace"/>):
    /// across from the far wall's middle, in a near corner, or at the plan's camera spot.
    /// </summary>
    private sealed class Frame
    {
        private readonly double _leftmost;

        /// <summary>The frame for a room seen looking at one of its walls.</summary>
        /// <param name="outline">The room's walls.</param>
        /// <param name="view">The number of the wall in view.</param>
        /// <param name="corner">The camera's place chosen: across from the wall's middle, in a near corner, or at the spot.</param>
        /// <param name="spot">The plan's camera spot, if any.</param>
        public Frame(RoomOutline outline, int view, ViewCorner corner, OutlinePoint? spot)
        {
            (Outline, View, Far) = (outline, view, outline.Walls[view]);
            var alongs = outline.Points.Select(p => Along(p.X, p.Y)).ToList();
            var facing = outline.Facing(view);

            _leftmost = alongs.Min();
            Across = alongs.Max() - _leftmost;
            Deep = facing?.Distance ?? outline.Points.Max(p => (p.X - Far.Start.X) * Far.NormalX + (p.Y - Far.Start.Y) * Far.NormalY);
            Near = facing?.Wall ?? -1;
            // The near wall's ends (the room's sides when there is none).
            var near = facing is { } found ? Outline.Walls[found.Wall] : null;
            var ends = near is null ? new[] { 0, Across } : new[] { Along(near.Start.X, near.Start.Y) - _leftmost, Along(near.End.X, near.End.Y) - _leftmost };
            var geometry = new ViewGeometry(Across, Deep, Far.Length / 2 - _leftmost, ends.Min(), ends.Max(), spot is null ? null : Point(spot.X, spot.Y));

            CameraPlace = CameraPlace.For(corner, geometry);
            Pose = CameraPlace.Pose(geometry);
            var (along, stand) = (Pose.FromLeft + _leftmost, Pose.Stand);

            Camera = new OutlinePoint(Far.Start.X + Far.Dx * along + Far.NormalX * stand, Far.Start.Y + Far.Dy * along + Far.NormalY * stand);
        }

        /// <summary>The room's walls.</summary>
        public RoomOutline Outline { get; }

        /// <summary>The number of the wall the photo looks at.</summary>
        public int View { get; }

        /// <summary>The wall the photo looks at.</summary>
        public OutlineWall Far { get; }

        /// <summary>Where the camera stands: across from the far wall's middle, in a near corner, or at the plan's spot.</summary>
        public CameraPlace CameraPlace { get; }

        /// <summary>Where the camera stands from the photo's left wall and the far wall, how it is turned, and its lens.</summary>
        public CameraPose Pose { get; }

        /// <summary>The room's size from the photo's left wall to its right wall.</summary>
        public double Across { get; }

        /// <summary>The room's size from the camera's wall to the far wall.</summary>
        public double Deep { get; }

        /// <summary>The number of the wall behind the camera, or -1 when there is none.</summary>
        public int Near { get; }

        /// <summary>Where the camera stands on the plan.</summary>
        public OutlinePoint Camera { get; }


        /// <summary>Whether the photo looks across the plan's width (at a wall running down the plan), so its across and deep swap.</summary>
        public bool Sideways => Far.Dx == 0;

        /// <summary>A point of the plan in the photo: its distance from the left wall and from the far wall.</summary>
        /// <param name="x">Across the plan, in centimetres.</param>
        /// <param name="y">Down the plan, in centimetres.</param>
        public (double FromLeft, double FromFar) Point(double x, double y)
        {
            return (Along(x, y) - _leftmost, (x - Far.Start.X) * Far.NormalX + (y - Far.Start.Y) * Far.NormalY);
        }

        /// <summary>Whether the camera sees a wall's face: it isn't the wall behind the camera and faces towards the camera.</summary>
        /// <param name="wall">The wall's number.</param>
        public bool Faces(int wall)
        {
            if (wall == Near)
            {
                return false;
            }

            var own = Outline.Walls[wall];
            var middle = own.Point(own.Length / 2);

            return (Camera.X - middle.X) * own.NormalX + (Camera.Y - middle.Y) * own.NormalY > 0;
        }

        /// <summary>Whether a wall runs the same way as the far wall (it faces the camera).</summary>
        /// <param name="wall">The wall's number.</param>
        public bool Parallel(int wall)
        {
            return (Outline.Walls[wall].Dx == 0) == Sideways;
        }

        /// <summary>Whether a side wall is on the photo's left: it faces right.</summary>
        /// <param name="wall">The wall's number.</param>
        public bool OnLeft(int wall)
        {
            var own = Outline.Walls[wall];

            return own.NormalX * Far.Dx + own.NormalY * Far.Dy > 0;
        }

        /// <summary>Where a point along a wall is, in words: on the far wall, a side wall, or (rooms that aren't rectangles) another wall.</summary>
        /// <param name="wall">The wall's number.</param>
        /// <param name="along">From the wall's left end as seen from inside facing it, in centimetres.</param>
        public string Place(int wall, double along)
        {
            var point = Outline.Walls[wall].Point(along);
            var (fromLeft, fromFar) = Point(point.X, point.Y);

            if (wall == View)
            {
                return B.Prompt.OnFarWall(Cm(fromLeft));
            }

            if (Outline.IsRectangle)
            {
                return B.Prompt.OnSideWall(OnLeft(wall), Cm(fromFar));
            }

            return Parallel(wall) ? B.Prompt.OnStepWall(Cm(fromFar), Cm(fromLeft)) : B.Prompt.OnSideWallAt(OnLeft(wall), Cm(fromLeft), Cm(fromFar));
        }

        /// <summary>
        /// A wall by the name the photo knows it by: the far wall, the left or right wall, or a wall facing the camera;
        /// <c>null</c> for the wall behind the camera, or one the camera doesn't see.
        /// </summary>
        /// <param name="wall">The wall's number.</param>
        public string? Name(int wall)
        {
            var names = B.Prompt.WallNames;

            if (wall == View)
            {
                return names.Far;
            }

            if (wall == Near || wall >= Outline.Walls.Count || !Faces(wall))
            {
                return null;
            }

            return Parallel(wall) ? names.Facing : OnLeft(wall) ? names.Left : names.Right;
        }

        /// <summary>Which way an object turned on the plan faces in the photo.</summary>
        /// <param name="rotation">Its turn, clockwise from above; at 0 it faces the plan's front.</param>
        public string Facing(int rotation)
        {
            // The direction its front faces on the plan (x across, y down towards the front).
            var (dx, dy) = (((rotation % 360) + 360) % 360) switch
            {
                90 => (-1, 0),
                180 => (0, -1),
                270 => (1, 0),
                _ => (0, 1),
            };
            // The same direction in the photo: to the right (along the far wall), and towards the camera (its normal).
            var (right, toward) = (dx * Far.Dx + dy * Far.Dy, dx * Far.NormalX + dy * Far.NormalY);

            if (CameraPlace.Diagonal)
            {
                return toward > 0 ? B.Prompt.FacingNearWall : toward < 0 ? B.Prompt.FacingAway : right > 0 ? B.Prompt.FacingRightWall : B.Prompt.FacingLeftWall;
            }

            return toward > 0 ? B.Prompt.FacingCamera : toward < 0 ? B.Prompt.FacingAway : right > 0 ? B.Prompt.FacingRight : B.Prompt.FacingLeft;
        }

        /// <summary>How far along the far wall a point of the plan is, from the far wall's left end.</summary>
        /// <param name="x">Across the plan.</param>
        /// <param name="y">Down the plan.</param>
        private double Along(double x, double y)
        {
            return (x - Far.Start.X) * Far.Dx + (y - Far.Start.Y) * Far.Dy;
        }
    }
}
