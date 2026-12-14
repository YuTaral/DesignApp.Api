using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;
using DesignApp.Application.Objects;
using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;
using SL = DesignApp.Application.Constants.Builder.Layout;

namespace DesignApp.Application.Helpers;

/// <summary>
/// The furniture, windows and door a new built room starts with, sized and placed for its type and size by common
/// design rules: a door near the front of the left wall (with room for it to swing), windows on the back wall with glass
/// of about a tenth of the floor area (the usual daylight rule) at the usual sill height, and the room type's main
/// furniture against the walls with the usual clearances (90 cm walkways, 45 cm from a sofa to its coffee table, 60 cm
/// beside a bed, room behind dining chairs). Objects that don't fit a small room are left out; nothing overlaps, and no
/// tall object stands in front of a window or door.
/// </summary>
/// <remarks>
/// Positions are in centimetres on the floor plan (x across from the left wall, y down from the back wall); the photo
/// looks at the back wall from the front, so the back wall holds the windows and the furniture faces into the room.
/// </remarks>
public static class StarterLayout
{
    /// <summary>Use one deterministic layout for the rendered guide and its scale instructions. Custom outlines cannot use rectangular fitting.</summary>
    internal static IReadOnlyList<PlanItem> PhotoItems(RoomPlan plan, PhotoPalette colors, IObjectCatalog catalog)
    {
        if (plan.Items.Count != 0 || !plan.Outline.IsRectangle)
        {
            return [];
        }

        return For(plan.RoomType, plan.Width, plan.Length, plan.Height, catalog.ForRoom(plan.RoomType), colors);
    }

    /// <summary>The starting objects of a room.</summary>
    /// <param name="type">The room type.</param>
    /// <param name="width">The room's width, in metres.</param>
    /// <param name="length">The room's length, in metres.</param>
    /// <param name="height">The ceiling height, in metres.</param>
    /// <param name="catalog">The room type's objects (with the windows and doors), for their names, sizes and colors.</param>
    /// <param name="guide">Automatic photo colors. Omit for the editable suggested layout.</param>
    /// <returns>The objects, the door and windows first.</returns>
    public static IReadOnlyList<PlanItem> For(RoomType type, double width, double length, double height, IReadOnlyList<CatalogObject> catalog, PhotoPalette? guide = null)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        var room = new LayoutRoom(width * 100, length * 100, height * 100, catalog)
        {
            Finishes = guide is null ? StarterFinish.For(type) : null,
            Guide = guide,
            GuideRoom = type,
        };
        var wet = type is RoomType.Kitchen or RoomType.Bathroom or RoomType.Laundry;

        room.Door();
        var dressed = wet
            ? new WindowCovering(CoveringKind.RollerBlind, HexColor.Parse(SL.CoveringColor), SL.BlindFabric, CurtainLength.Sill)
            : new WindowCovering(CoveringKind.Sheers, HexColor.Parse(SL.CoveringColor), SL.SheerFabric, CurtainLength.Floor);

        // Broader glazing behind the lounge and dining area, with a solid wall for the media unit.
        var glazing = type switch
        {
            RoomType.Bathroom => SL.BathroomGlassShare,
            RoomType.LivingRoom or RoomType.DiningRoom => SL.GlassShare * 1.6,
            _ => SL.GlassShare,
        };

        room.Windows(wet ? SL.WetSill : SL.Sill, glazing, dressed);

        switch (type)
        {
            case RoomType.LivingRoom:
                LivingRoom(room);
                break;
            case RoomType.Bedroom:
                Bedroom(room);
                break;
            case RoomType.Kitchen:
                Kitchen(room);
                break;
            case RoomType.Bathroom:
                Bathroom(room);
                break;
            case RoomType.DiningRoom:
                DiningRoom(room);
                break;
            case RoomType.HomeOffice:
                HomeOffice(room);
                break;
            case RoomType.KidsRoom:
                KidsRoom(room);
                break;
            case RoomType.Hallway:
                Hallway(room);
                break;
            case RoomType.Laundry:
                Laundry(room);
                break;
            case RoomType.WalkInCloset:
                WalkInCloset(room);
                break;
        }

        CeilingLights(type, room);

        return room.Items;
    }

    /// <summary>
    /// The ceiling lights a furnished room starts with: a grid of spotlights in a kitchen, bathroom or laundry (and two
    /// pendants over a kitchen island), a chandelier over a dining table, a pendant in a living room, and a flush ceiling lamp
    /// elsewhere, in the room's middle unless over what they light.
    /// </summary>
    /// <param name="type">The room type.</param>
    /// <param name="room">The room, furnished.</param>
    private static void CeilingLights(RoomType type, LayoutRoom room)
    {
        var (w, l) = (room.Width, room.Length);
        var table = room.Items.FirstOrDefault(i => i.Shape is ItemShape.Table);
        var island = room.Items.FirstOrDefault(i => i.Label.Contains(SL.IslandWord, StringComparison.Ordinal));
        var overIsland = () =>
        {
            if (island is { } i)
            {
                room.Light(SL.CeilingLightKeys[CeilingLight.Pendant], i.X - i.Width / 4, i.Y);
                room.Light(SL.CeilingLightKeys[CeilingLight.Pendant], i.X + i.Width / 4, i.Y);
            }
        };

        switch (type)
        {
            case RoomType.Kitchen or RoomType.Bathroom or RoomType.Laundry:
                room.Light(SL.CeilingLightKeys[CeilingLight.Spotlights], w / 2, l / 2, width: w - 2 * SL.SpotInset, depth: l - 2 * SL.SpotInset);
                overIsland();
                break;
            case RoomType.DiningRoom:
                room.Light(SL.CeilingLightKeys[CeilingLight.Chandelier], table?.X ?? w / 2, table?.Y ?? l / 2);
                break;
            case RoomType.LivingRoom:
                room.Light(SL.CeilingLightKeys[CeilingLight.Pendant], w / 2, l / 2);
                break;
            default:
                room.Light(SL.CeilingLightKeys[CeilingLight.FlushLight], w / 2, l / 2);
                break;
        }
    }

    /// <summary>
    /// The finish a furnished room of a type starts with: tiled walls in a bathroom, an accent wall behind the bed in a
    /// bedroom (the right wall) and a kids' room, the plain finish elsewhere. Its ceiling lights are objects (see
    /// <see cref="CeilingLights"/>).
    /// </summary>
    /// <param name="type">The room type.</param>
    public static RoomFinish FinishFor(RoomType type)
    {
        var plain = RoomFinish.Default;

        return type switch
        {
            RoomType.Bathroom => new RoomFinish(WallFinish.Tiles, [], plain.CeilingColor, plain.TrimColor, plain.TimeOfDay),
            RoomType.Bedroom => Accent(plain, HexColor.Parse(SL.BedroomAccent)),
            RoomType.KidsRoom => Accent(plain, HexColor.Parse(SL.KidsAccent)),
            _ => plain,
        };
    }

    /// <summary>A finish with the right wall (behind or beside the bed) painted in its own color.</summary>
    /// <param name="plain">The finish to start from.</param>
    /// <param name="color">The wall's color.</param>
    private static RoomFinish Accent(RoomFinish plain, HexColor color)
    {
        return new RoomFinish(plain.Walls, [new WallLook((int)PlanWall.Right, WallFinish.Paint, color)], plain.CeilingColor, plain.TrimColor, plain.TimeOfDay);
    }

    /// <summary>
    /// A sofa along the left wall with art above it, facing a TV stand on the right with the TV hung above it, a coffee
    /// table and rug between them, an armchair, lamp, side table, plant and bookshelf, and a radiator under the window.
    /// </summary>
    /// <param name="room">The room.</param>
    private static void LivingRoom(LayoutRoom room)
    {
        var (w, l) = (room.Width, room.Length);
        var free = room.FreeAlongLeft;
        var sofa = room.Size("sofa", Math.Clamp(free - 2 * SL.SideGap, 140, 220));
        // Leave the back corner free for a second sofa at right angles to the first.
        var depth = room.Get("sofa")?.Depth ?? 95;
        var tvDepth = room.Get("tv-stand")?.Depth ?? 40;
        var pair = w >= 410 && free >= sofa.Width + 120 &&
            (room.Guide is null || w >= depth + SL.ReturnSofaWidth + tvDepth + SL.Walkway + 10);
        var sofaY = Math.Max(sofa.Width / 2 + (pair ? 105 : SL.SideGap), free / 2);
        var compact = room.Guide is not null && sofa.Width < 180;
        var sofaPlaced = room.Against("sofa", PlanWall.Left, sofaY, sofa.Width, label: compact ? "two-seat sofa" : null);

        if (sofaPlaced is { } s)
        {
            var tableLength = Math.Clamp(sofa.Width * 0.6, 80, 120);
            var halfDepth = (room.Get("coffee-table")?.Depth ?? 60) / 2;
            var tableX = depth + SL.SofaToTable + halfDepth;
            var tableY = pair ? Math.Max(s.Y, depth + SL.SofaToTable + tableLength / 2) : s.Y;

            // The table only goes in when a walkway is left between it and the TV.
            if (w - (tableX + halfDepth) - tvDepth >= SL.Walkway)
            {
                room.Place("coffee-table", tableX, tableY, 90, width: tableLength);

                // Leave the approach from the door open. A footstool belongs in the reading corner.
                if (w >= 450 && l >= 450)
                {
                    room.Place("ottoman", w - 105, 125, 0);
                }
            }

            // The rug reaches under both sofas' front feet and stops before the media unit.
            var rugWidth = Math.Min(w - depth - tvDepth, 260);
            var rugLength = Math.Min(sofa.Width + 60, l - 60);

            room.Rug("rug", depth - 25 + rugWidth / 2, pair ? depth - 25 + rugLength / 2 : s.Y, rugWidth, rugLength);

            if (room.Against("tv-stand", PlanWall.Right, s.Y, Math.Clamp(free - 130, 100, 260)) is { } tv)
            {
                room.Hang("wall-tv", PlanWall.Right, tv.Y);
            }

            room.Hang("art-set", PlanWall.Left, s.Y);
            room.Against("side-table", PlanWall.Left, s.Y - sofa.Width / 2 - 30);
            room.Corner("floor-lamp", PlanWall.Back, PlanWall.Left);
        }

        if (!pair || room.Against("sofa", PlanWall.Back, depth + 100, width: SL.ReturnSofaWidth) is null)
        {
            var chairWidth = room.Get("armchair")?.Width ?? 85;

            if (room.Guide is null || w >= depth + chairWidth + SL.Walkway + tvDepth)
            {
                room.Against("armchair", PlanWall.Back, w - 110);
            }
        }

        room.Corner("plant", PlanWall.Back, PlanWall.Right);
        room.Against("bookshelf", PlanWall.Right, l - 55);
        room.UnderWindow("radiator");
    }

    /// <summary>
    /// The bed's headboard on the right wall with art above it, a nightstand with a lamp each side and a bench at its foot,
    /// a wardrobe on the left wall, a rug, a dresser with a mirror above it, an armchair with a floor lamp, a plant, and a
    /// radiator under the window.
    /// </summary>
    /// <param name="room">The room.</param>
    private static void Bedroom(LayoutRoom room)
    {
        var (w, l) = (room.Width, room.Length);
        var nightstand = room.Get("nightstand")?.Width ?? 45;
        var wardrobeDepth = room.Get("wardrobe")?.Depth ?? 60;
        // A double bed when it leaves room beside it; otherwise a smaller one.
        double bedWidth = l >= 160 + 2 * (nightstand + 10) + 40 ? 160 : l >= 120 + 2 * SL.BedSide ? 120 : 90;
        var bedLength = w - 210 >= SL.Walkway + 60 ? 210 : SL.BedLength;

        if (room.Guide is not null)
        {
            // Turn a bed lengthwise when even the shortest standard bed would block the foot passage.
            if (w < SL.BedLength + SL.BedSide)
            {
                var width = w >= SL.CompactWidth + 2 * SL.BedSide ? SL.CompactWidth : SL.SingleWidth;
                var label = width == SL.CompactWidth ? "small double bed" : "single bed";

                // The back wall carries the window. Keep the high headboard on the solid front wall.
                if (room.Against("double-bed", PlanWall.Front, w - width / 2, width, SL.BedLength, label) is { } narrow)
                {
                    room.Against("nightstand", PlanWall.Front, narrow.X - (width + nightstand) / 2);
                }

                return;
            }

            bedWidth = w - bedLength >= SL.Walkway && l >= SL.DoubleWidth + 2 * SL.BedSide
                ? SL.DoubleWidth : l >= SL.CompactWidth + 2 * SL.BedSide ? SL.CompactWidth : SL.SingleWidth;
        }

        var bedY = l / 2;
        var bed = room.Against("double-bed", PlanWall.Right, bedY, bedWidth, bedLength, bedWidth == SL.DoubleWidth ? null : bedWidth == SL.CompactWidth ? "small double bed" : "single bed");

        if (bed is { } b)
        {
            room.Against("nightstand", PlanWall.Right, b.Y - bedWidth / 2 - 5 - nightstand / 2);
            room.Against("nightstand", PlanWall.Right, b.Y + bedWidth / 2 + 5 + nightstand / 2);
            room.Rug("rug", w - bedLength * 0.55, b.Y, Math.Min(230, w - 100), Math.Min(bedWidth + 90, l - 60));
            room.Hang("art-set", PlanWall.Right, b.Y);

            // A bench across the bed's foot, when a walkway is left between it and the wardrobe.
            if (w - bedLength - 45 - wardrobeDepth >= SL.Walkway)
            {
                room.Place("bed-bench", w - bedLength - 25, b.Y, 90, width: Math.Min(130, bedWidth - 20));
            }
        }

        if (w - bedLength >= wardrobeDepth + (room.Guide is null ? SL.BedSide : SL.Walkway))
        {
            room.Against("wardrobe", PlanWall.Left, room.FreeAlongLeft / 2, Math.Clamp(room.FreeAlongLeft - 40, 80, 220));
        }
        else if (room.Guide is null || (l - bedWidth) / 2 >= wardrobeDepth + SL.BedSide)
        {
            room.Against("wardrobe", PlanWall.Front, w - 65, 110);
        }

        // Keep the side passage clear of storage and lounge furniture in compact sleeping areas.
        if (room.Guide is not null && (l - bedWidth) / 2 < SL.BedSide + (room.Get("dresser")?.Depth ?? 45))
        {
            return;
        }

        if (room.Against("dresser", PlanWall.Back, w * 0.4) is { } dresser)
        {
            room.Hang("mirror", PlanWall.Back, dresser.X);
        }

        room.Against("reading-chair", PlanWall.Back, 105);
        room.Corner("floor-lamp", PlanWall.Back, PlanWall.Left);
        room.Corner("plant", PlanWall.Back, PlanWall.Right);
        room.UnderWindow("radiator");
    }

    /// <summary>
    /// The back wall's worktop: the sink under the window with the dishwasher beside it, the cooker with its hood, the
    /// fridge at the end, base cabinets between them and wall cabinets above them; a bin on the left,
    /// open shelves on the right, and an island with stools or a table with chairs.
    /// </summary>
    /// <param name="room">The room.</param>
    private static void Kitchen(LayoutRoom room)
    {
        var (w, l) = (room.Width, room.Length);
        var tableLength = Math.Clamp(w - 2 * 100, 80, 140);
        var tableY = (60 + SL.KitchenAisle + l) / 2;
        var fridge = KitchenRun(room);

        // A side pantry hard against the back run blocks the first cabinet's doors.
        if (room.Guide is null)
        {
            room.Place("bin", 15, room.FreeAlongLeft - 20, 270);
        }

        room.Hang("open-shelves", PlanWall.Right, (fridge?.Depth ?? 65) + 80);

        if (Island(room, l) is not null)
        {
            return;
        }

        // End chairs and occupied seats also need a clear route to the door.
        if (room.Guide is not null)
        {
            var chair = room.Get("chair")?.Depth ?? 52;
            var tableDepth = room.Get("dining-table")?.Depth ?? 90;
            var run = KitchenDepth(room);

            tableLength = Math.Min(tableLength, w - 2 * (chair + SL.Walkway));
            tableY = run + SL.KitchenAisle + chair + tableDepth / 2;

            if (tableLength < 80 || l - tableY < tableDepth / 2 + chair + SL.Walkway)
            {
                return;
            }
        }

        if (room.Place("dining-table", w / 2, tableY, 0, width: tableLength) is not null)
        {
            room.Chairs("chair", w / 2, tableY, tableLength, room.Get("dining-table")?.Depth ?? 80, 0);
        }
    }

    /// <summary>
    /// The back wall's kitchen run: the sink under the window with the dishwasher beside it, the cooker with its hood
    /// between the windows (or round the corner on the right wall when windows fill the back wall, as the hood can't hang
    /// over glass), the fridge at the end, base cabinets between them and wall cabinets above them.
    /// </summary>
    /// <param name="room">The room.</param>
    /// <returns>The fridge, if it fits.</returns>
    private static PlanItem? KitchenRun(LayoutRoom room)
    {
        var w = room.Width;
        var cookerWidth = room.Get("cooker")?.Width ?? 60;
        var wanted = LayoutRoom.Within(w * 0.4, cookerWidth / 2 + 40, w - 70 - cookerWidth);
        var fridge = room.Against("fridge", PlanWall.Back, w - 30);
        var clear = ClearOfBackWindows(room, Math.Max(cookerWidth, room.Get("cooker-hood")?.Width ?? 60), wanted, fridge);
        var cooker = clear is { } x
            ? room.Against("cooker", PlanWall.Back, x)
            : room.Against("cooker", PlanWall.Right, (fridge?.Depth ?? 0) + SL.SideGap + cookerWidth / 2);
        var sink = room.Against("sink-unit", PlanWall.Back, room.BackWindow()?.X ?? w * 0.7);

        if (sink is { } k)
        {
            room.Against("dishwasher", PlanWall.Back, k.X + k.Width / 2 + 30);
        }

        if (cooker is { } c)
        {
            // Above the cooker on whichever wall it stands against (facing left, it is on the right wall).
            var onRight = c.Rotation == 90;

            room.Hang("cooker-hood", onRight ? PlanWall.Right : PlanWall.Back, onRight ? c.Y : c.X);
        }

        if (fridge is null)
        {
            fridge = room.Against("fridge", PlanWall.Left, 95);
        }

        // The worktop fills the rest of the back wall, with wall cabinets above it where there is no window.
        foreach (var run in room.FillBack("base-cabinets"))
        {
            room.Hang("upper-cabinets", PlanWall.Back, run.X, width: run.Width);
        }

        return fridge;
    }

    /// <summary>
    /// Where along the back wall something as wide as a cooker and its hood fits between the windows (and clear of the
    /// fridge), as near a point as it can; <c>null</c> when windows leave no such gap.
    /// </summary>
    /// <param name="room">The room, with its windows.</param>
    /// <param name="width">The width it needs.</param>
    /// <param name="wanted">Where its middle should be, across the plan.</param>
    /// <param name="fridge">The fridge on the back wall, if any.</param>
    private static double? ClearOfBackWindows(LayoutRoom room, double width, double wanted, PlanItem? fridge)
    {
        var taken = room.Items
            .Where(i => i.Shape == ItemShape.Window && i.Wall == (int)PlanWall.Back)
            .Select(i => (From: i.X - i.Width / 2, To: i.X + i.Width / 2))
            .Concat(fridge is { } f ? [(From: f.X - f.Width / 2, To: f.X + f.Width / 2)] : [])
            .OrderBy(t => t.From)
            .ToList();
        var gaps = taken
            .Append((From: room.Width, To: room.Width))
            .Select((t, n) => (From: n == 0 ? 0 : taken[n - 1].To, To: t.From))
            .Where(g => g.To - g.From >= width);

        return gaps
            .Select(g => (double?)Math.Clamp(wanted, g.From + width / 2, g.To - width / 2))
            .OrderBy(x => Math.Abs(x!.Value - wanted))
            .FirstOrDefault();
    }

    /// <summary>Measure the deepest projection of the installed run, including a cooker on the return wall.</summary>
    private static double KitchenDepth(LayoutRoom room)
    {
        return room.Items.Where(i => i.Wall is null && i.Shape == ItemShape.Box)
            .Select(i => i.Y + (i.Rotation is 90 or 270 ? i.Width : i.Depth) / 2).DefaultIfEmpty(60).Max();
    }

    /// <summary>
    /// A kitchen island across the room, a kitchen aisle in front of the back run, with stools on its far side, when it
    /// leaves a walkway before <paramref name="before"/> (such as the front wall).
    /// </summary>
    /// <param name="room">The room.</param>
    /// <param name="before">Where the floor kept free for the island ends, down the plan.</param>
    /// <returns>The island, or <c>null</c> when it doesn't fit.</returns>
    private static PlanItem? Island(LayoutRoom room, double before)
    {
        var w = room.Width;
        var halfDepth = room.Guide is null ? 45 : (room.Get("island")?.Depth ?? 90) / 2;
        var seat = room.Guide is null ? 50 : (room.Get("stool")?.Depth ?? 40) + 2 * SL.StoolGap;
        var run = room.Guide is null ? 60 : KitchenDepth(room);
        var islandY = run + halfDepth + Math.Clamp(before / 2 - 120, SL.KitchenAisle, 140);
        var islandLength = Math.Clamp(w - 2 * SL.KitchenAisle, 120, 260);

        if (w < islandLength + 2 * SL.KitchenAisle || before < islandY + halfDepth + seat + SL.Walkway || room.Place("island", w / 2, islandY, 0, width: islandLength) is not { } island)
        {
            return null;
        }

        var stools = Math.Min(3, (int)(islandLength / SL.PlaceWidth));

        for (var i = 0; i < stools; i++)
        {
            room.Place("stool", w / 2 - islandLength / 2 + islandLength / stools * (i + 0.5), islandY + halfDepth + seat / 2, 180);
        }

        return island;
    }

    /// <summary>
    /// A bath under the window or a compact shower, a vanity with a mirror on the solid right wall,
    /// the toilet further down that wall, a tall cabinet, a towel rail with towels, a bath mat, a laundry basket and a plant.
    /// </summary>
    /// <param name="room">The room.</param>
    private static void Bathroom(LayoutRoom room)
    {
        var (w, l) = (room.Width, room.Length);
        var bath = w >= 170 + 80 + 20 ? room.Against("bathtub", PlanWall.Back, Math.Clamp(w - 80 - 20, 150, 170) / 2, Math.Clamp(w - 80 - 20, 150, 170)) : null;
        var wet = bath ?? room.Corner("shower", PlanWall.Back, PlanWall.Left);

        if (wet is { } t)
        {
            room.Rug("bath-mat", t.X, t.Y + t.Depth / 2 + 30, 80, 50);
            room.Hang("bath-shelf", PlanWall.Back, t.X);
        }

        if (room.Against("vanity", PlanWall.Right, 90, width: Math.Clamp(l - 155, 60, 110)) is { } vanity)
        {
            room.Hang("mirror-cabinet", PlanWall.Right, vanity.Y, width: Math.Min(90, vanity.Width));
        }

        room.Against("toilet", PlanWall.Right, Math.Max(l * 0.62, 155));

        if (bath is not null && w >= 330 && l >= 360)
        {
            room.Against("glass-shower", PlanWall.Left, 155);
        }

        room.Against("tall-cabinet", PlanWall.Right, l - 40);
        room.Against("towel-rail", PlanWall.Left, Math.Min(l * 0.45, room.FreeAlongLeft - 40));
        room.Against("laundry-basket", PlanWall.Left, room.FreeAlongLeft - 30);
        room.Against("plant", PlanWall.Left, 30);
    }

    /// <summary>
    /// A dining table in the middle along the longer side with chairs all round, a rug under it, a sideboard with art
    /// above it (or on the left wall), a display cabinet, a lamp, a plant, and a radiator under the window.
    /// </summary>
    /// <param name="room">The room.</param>
    private static void DiningRoom(LayoutRoom room)
    {
        var (w, l) = (room.Width, room.Length);
        var chairDepth = room.Get("chair")?.Depth ?? 52;
        var along = l > w;
        var (longSide, shortSide) = along ? (l, w) : (w, l);
        var tableLength = Math.Clamp(longSide - 2 * (chairDepth + SL.BehindChair) - 45, 0, 240);
        var tableDepth = room.Get("dining-table")?.Depth ?? 90;
        var rotation = along ? 90 : 0;
        var fits = tableLength >= 120 && shortSide >= tableDepth + 2 * (chairDepth + SL.BehindChair);
        var middle = (x: w / 2, y: (l + (room.Get("sideboard")?.Depth ?? 45)) / 2);

        if (fits && room.Place("dining-table", middle.x, middle.y, rotation, width: tableLength) is not null)
        {
            var (spanX, spanY) = along ? (tableDepth, tableLength) : (tableLength, tableDepth);

            room.Rug("rug", middle.x, middle.y, Math.Min(spanX + 2 * 60, w - 40), Math.Min(spanY + 2 * 60, l - 40));
            room.Chairs("chair", middle.x, middle.y, tableLength, tableDepth, rotation);
        }
        else
        {
            CompactDining(room);
        }

        var sideboard = room.Against("sideboard", PlanWall.Back, w / 2, Math.Clamp(w - 120, 90, 180));

        room.HangAny("art-set", (PlanWall.Back, sideboard?.X ?? w / 2), (PlanWall.Left, room.FreeAlongLeft / 2));
        room.Against("display-cabinet", PlanWall.Right, 70);
        room.Corner("plant", PlanWall.Back, PlanWall.Left);
        room.Corner("floor-lamp", PlanWall.Back, PlanWall.Right);
        room.UnderWindow("radiator");
    }

    /// <summary>A small round table takes one seat on each axis, keeping the corners open.</summary>
    private static void CompactDining(LayoutRoom room)
    {
        var (w, l) = (room.Width, room.Length);
        var diameter = Math.Clamp(Math.Min(w, l) - 140, 80, 115);
        var middle = (x: w / 2, y: l / 2);

        if (room.Place("round-table", middle.x, middle.y, 0, diameter, diameter) is not null)
        {
            room.Rug("rug", middle.x, middle.y, Math.Min(diameter + 120, w - 40), Math.Min(diameter + 120, l - 40));
            room.Chairs("chair", middle.x, middle.y, diameter, diameter, 0);
        }
    }

    /// <summary>Side daylight at the desk, storage within reach and a separate reading corner.</summary>
    private static void HomeOffice(LayoutRoom room)
    {
        var (w, l) = (room.Width, room.Length);
        var deskWidth = Math.Clamp(l - 120, 100, 160);
        var desk = room.Against("desk", PlanWall.Right, Math.Max(deskWidth / 2 + 20, l * 0.35), deskWidth);

        if (desk is { } d)
        {
            room.Place("office-chair", w - d.Depth - 35, d.Y, 270);
            if (room.Hang("wall-shelves", PlanWall.Right, d.Y, width: d.Width, elevation: d.Height + 65) is null)
            {
                room.Hang("pinboard", PlanWall.Right, d.Y);
            }

            room.Against("filing-cabinet", PlanWall.Right, d.Y + d.Width / 2 + 25);
            room.Rug("rug", w - d.Depth - 40, d.Y, Math.Min(160, w - 80), Math.Min(d.Width + 40, l - 40));
        }

        room.Against("bookshelf", PlanWall.Left, 55);
        room.Against("armchair", PlanWall.Left, room.FreeAlongLeft - 55);
        room.Against("floor-lamp", PlanWall.Left, room.FreeAlongLeft - 125);
        room.Against("printer-cabinet", PlanWall.Back, w / 2);
        room.Corner("plant", PlanWall.Back, PlanWall.Right);
        room.UnderWindow("radiator");
    }

    /// <summary>
    /// A single bed along the right wall with its head at the back and wall stickers above it, a nightstand, a wardrobe and
    /// toy box on the left, a desk with its chair, a bookcase, a rug, a beanbag, a low play table when there is room, and a lamp.
    /// </summary>
    /// <param name="room">The room.</param>
    private static void KidsRoom(LayoutRoom room)
    {
        var (w, l) = (room.Width, room.Length);
        var bedLength = room.Get("single-bed")?.Depth ?? 200;
        var bed = room.Place("single-bed", w - 45, bedLength / 2, 0);

        if (w >= 340)
        {
            room.Against("nightstand", PlanWall.Back, w - 115);
        }

        room.Against("wardrobe", PlanWall.Left, 60);
        room.Against("toy-box", PlanWall.Left, 60 + 50 + 60);

        if (room.Against("desk", PlanWall.Back, (w - 90) / 2, Math.Clamp(w - 155, 75, 110)) is { } desk)
        {
            room.Place("chair", desk.X, (room.Get("desk")?.Depth ?? 55) + 30, 180);
        }

        if (bed is { } b)
        {
            room.Hang("wall-stickers", PlanWall.Right, b.Y, elevation: b.Height + 20);
        }

        room.Against("kids-bookshelf", PlanWall.Right, bedLength + 55);
        room.Rug("rug", w / 2 - 20, l * 0.55, Math.Min(140, w - 200), Math.Min(200, l - 160));
        room.Place("beanbag", w - 80, bedLength + 60, 0);

        if (w >= 360 && l >= 440)
        {
            room.Place("play-table", w / 2 - 30, l * 0.53, 0);
        }

        room.Corner("floor-lamp", PlanWall.Back, PlanWall.Left);
    }

    /// <summary>
    /// A shoe cabinet with a mirror above it and a bench with coat hooks above it on the right wall, a console table on
    /// the back wall, a runner down the middle, an umbrella stand by the door, and a plant.
    /// </summary>
    /// <param name="room">The room.</param>
    private static void Hallway(LayoutRoom room)
    {
        var (w, l) = (room.Width, room.Length);

        if (room.Against("shoe-cabinet", PlanWall.Right, Math.Max(50, l * 0.36), Math.Clamp(l - 125, 65, 110)) is { } shoes)
        {
            room.Hang("mirror", PlanWall.Right, shoes.Y);
        }

        if (room.Against("entry-bench", PlanWall.Right, l * 0.66, Math.Clamp(l - 130, 70, 110)) is { } bench)
        {
            room.Hang("coat-hooks", PlanWall.Right, bench.Y);
        }

        if (w >= 200)
        {
            room.Against("console-table", PlanWall.Back, w / 2);
            room.Against("umbrella-stand", PlanWall.Left, room.FreeAlongLeft - 20);
        }

        room.Rug("runner", w / 2, l / 2, Math.Min(85, w - 65), Math.Min(340, l - 100));
        // Avoid a second coat station and keep the path opposite the entrance clear.
        room.Corner("plant", PlanWall.Back, PlanWall.Left);
    }

    /// <summary>
    /// The washing machine and dryer side by side on the back wall, the utility sink at the opposite end, base cabinets
    /// between them with wall cabinets above, a laundry basket with a shelf above it on the left, open
    /// shelving and a wall drying rack on the right, and an ironing board when there is room.
    /// </summary>
    /// <param name="room">The room.</param>
    private static void Laundry(LayoutRoom room)
    {
        var (w, l) = (room.Width, room.Length);

        if (room.Against("washing-machine", PlanWall.Back, 30) is { } washer)
        {
            room.Against("washing-machine", PlanWall.Back, washer.X + 60, label: "tumble dryer");
        }

        // Keep one uninterrupted folding counter between the machines and the sink.
        room.Against("utility-sink", PlanWall.Back, w - 30);
        room.Hang("wall-shelf", PlanWall.Back, 60, width: 110);

        foreach (var run in room.FillBack("base-cabinets"))
        {
            room.Hang("upper-cabinets", PlanWall.Back, run.X, width: run.Width);
        }

        // Keep an uninterrupted working aisle across the washer, dryer and utility sink.
        var clear = 60 + SL.Walkway;

        if (room.FreeAlongLeft >= clear + 40 && room.Place("laundry-basket", 20, room.FreeAlongLeft - 20, 270) is { } basket)
        {
            room.Hang("wall-shelf", PlanWall.Left, basket.Y);
        }

        if (l >= clear + 80)
        {
            room.Place("laundry-shelves", w - 17.5, clear + 40, 90);
        }

        room.Hang("drying-rack", PlanWall.Right, l - 70);

        if (w >= 240 && l >= 340)
        {
            room.Place("ironing-board", w - 17.5, l - 75, 90);
        }
    }

    /// <summary>
    /// Wardrobes down the right wall and open shelving with rails on the left, a dressing table under the window, an
    /// ottoman and an optional central island, shoe shelving after the rails, a rug, a floor
    /// mirror and a lamp.
    /// </summary>
    /// <param name="room">The room.</param>
    private static void WalkInCloset(LayoutRoom room)
    {
        var (w, l) = (room.Width, room.Length);
        var depth = room.Get("wardrobe")?.Depth ?? 60;
        var islandDepth = room.Get("closet-island")?.Depth ?? 60;
        var shoes = room.Get("shoe-shelves")?.Width ?? 90;

        room.Against("wardrobe", PlanWall.Right, l / 2, Math.Clamp(l - 30, 80, 300), label: "built-in wardrobes");

        // The rail along the left wall, then the shoe shelving after it: nothing stands against the front wall, where
        // the camera of the main view stands.
        if (room.Against("hanging-rail", PlanWall.Left, 0, Math.Clamp(room.FreeAlongLeft - shoes - 30, 80, 240)) is { } rail)
        {
            room.Against("shoe-shelves", PlanWall.Left, rail.Y + rail.Width / 2 + 10 + shoes / 2);
        }

        if (room.Against("dressing-table", PlanWall.Back, w / 2) is { } vanity && l >= 300)
        {
            room.Place("ottoman", vanity.X, vanity.Depth + 30, 0);
        }

        // Keep the central aisle empty in a narrow closet, including the approach to the vanity.
        if (w - 2 * depth - islandDepth >= 2 * SL.ClosetAisle && l >= 400)
        {
            var turn = w - 2 * depth - (room.Get("closet-island")?.Width ?? 120) >= 2 * SL.ClosetAisle ? 0 : 90;

            room.Place("closet-island", w / 2, l / 2 + 25, turn);
        }

        room.Against("laundry-hamper", PlanWall.Right, l - 30);

        room.Rug("rug", w / 2, l / 2, Math.Min(160, w - 2 * depth - 20), Math.Min(240, l - 100));
        room.Hang("floor-mirror", PlanWall.Front, w - 50);
        room.Corner("floor-lamp", PlanWall.Back, PlanWall.Left);
    }
}
