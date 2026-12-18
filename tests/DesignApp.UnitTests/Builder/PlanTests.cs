using DesignApp.Application.Helpers;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Application.UseCases;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Extensions;
using DesignApp.Domain.Objects;
using DesignApp.Infrastructure.Ai;
using DesignApp.Infrastructure.Ai.Fakes;
using DesignApp.Infrastructure.Builder;
using DesignApp.Infrastructure.Database;
using DesignApp.Infrastructure.Photos;
using DesignApp.Tests;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SkiaSharp;
using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Builder;

/// <summary>
/// The room builder: the rules of a built room and its objects, the common objects of each room type, the fake AI, and
/// turning a built room into a photo and a new room.
/// </summary>
public class PlanTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 13, 20, 0, 0, TimeSpan.Zero);
    private static readonly IOptions<AiOptions> NoDelay = Options.Create(new AiOptions { UseFakes = true });
    private static readonly HexColor Wall = HexColor.Parse("#E8E2D6");
    private static readonly HexColor Floor = HexColor.Parse("#B89B7A");

    private readonly FakePlans _plans = new();
    private readonly FakeRooms _rooms = new();
    private readonly FakeStorage _storage = new();
    private readonly FakeDesigns _designs = new();

    private static RoomPlan NewPlan(double width = 4, double length = 5, double height = 2.6)
    {
        return RoomPlan.Create(Guid.CreateVersion7(Now), "user-1", "", RoomType.LivingRoom, width, length, height, Wall, Floor, FloorType.Wood, AiMode.Fake, Now);
    }

    private static PlanItem Sofa(double x = 200, double y = 80)
    {
        return new PlanItem("sofa", ItemShape.Sofa, x, y, 220, 95, 85, 0, HexColor.Parse("#8A8580"));
    }

    [Theory]
    [InlineData(0.5, 5, 2.6)]
    [InlineData(4, 31, 2.6)]
    [InlineData(4, 5, 1.9)]
    [InlineData(4, 5, double.NaN)]
    public void A_built_room_keeps_its_walls_in_range(double width, double length, double height)
    {
        Assert.Equal(DesignApp.Domain.Constants.Messages.PlanWalls, Assert.Throws<DomainException>(() => NewPlan(width, length, height)).Message);
    }

    [Fact]
    public void A_built_room_has_a_known_type_a_short_name_and_at_most_sixty_objects()
    {
        Assert.Throws<DomainException>(() => RoomPlan.Create(Guid.NewGuid(), "user-1", "", (RoomType)99, 4, 5, 2.6, Wall, Floor, FloorType.Wood, AiMode.Fake, Now));
        Assert.Throws<DomainException>(() => RoomPlan.Create(Guid.NewGuid(), "user-1", new string('x', 81), RoomType.Bedroom, 4, 5, 2.6, Wall, Floor, FloorType.Wood, AiMode.Fake, Now));
        var plan = NewPlan();

        Assert.Equal(DesignApp.Domain.Constants.Messages.PlanItems,
            Assert.Throws<DomainException>(() => plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, Enumerable.Repeat(Sofa(), 61).ToList(), Now)).Message);

        plan.Update("  Our living room ", 4.2, 5, 2.7, Wall, Floor, FloorType.Wood, PlanWall.Back, [Sofa()], Now.AddMinutes(1));
        Assert.Equal(("Our living room", 4.2, 1, Now.AddMinutes(1)), (plan.Name, plan.Width, plan.Items.Count, plan.UpdatedAt));
    }

    [Fact]
    public void An_object_needs_a_name_real_sides_a_position_and_a_quarter_turn()
    {
        var color = HexColor.Parse("#FFFFFF");

        Assert.Throws<DomainException>(() => new PlanItem(" ", ItemShape.Box, 0, 0, 10, 10, 10, 0, color));
        Assert.Throws<DomainException>(() => new PlanItem("box", ItemShape.Box, 0, 0, 0, 10, 10, 0, color));
        Assert.Throws<DomainException>(() => new PlanItem("box", ItemShape.Box, 0, 0, 10, 10, 3001, 0, color));
        Assert.Throws<DomainException>(() => new PlanItem("box", ItemShape.Box, double.NaN, 0, 10, 10, 10, 0, color));
        Assert.Throws<DomainException>(() => new PlanItem("box", ItemShape.Box, 0, 0, 10, 10, 10, 45, color));
        Assert.Throws<DomainException>(() => new PlanItem("box", (ItemShape)99, 0, 0, 10, 10, 10, 0, color));
        Assert.Equal(270, new PlanItem(" box ", ItemShape.Box, 0, 0, 10, 10, 10, 270, color).Rotation);
    }

    [Fact]
    public void Every_room_type_offers_windows_doors_and_at_least_twelve_common_objects_of_real_sizes()
    {
        var catalog = new EmbeddedObjectCatalog();

        Assert.All(Enum.GetValues<RoomType>(), type =>
        {
            var objects = catalog.ForRoom(type);

            Assert.True(objects.Count(o => !o.Shape.IsOnWall()) >= 12, $"{type}: {objects.Count(o => !o.Shape.IsOnWall())} objects on the floor");
            // Every room offers things to hang: a painting, a mirror and a wall shelf at least.
            Assert.True(objects.Count(o => o.Shape.IsMounted()) >= 3);
            Assert.All(objects.Where(o => o.Shape.IsMounted()), o => Assert.True(o.Elevation > 0 && o.Depth <= Plans.MaxMountedDepth));
            Assert.Contains(objects, o => o.Shape == ItemShape.Window);
            Assert.Contains(objects, o => o.Shape == ItemShape.Door);
            Assert.Equal(objects.Count, objects.Select(o => o.Key).Distinct().Count());
            // Each comes in three variations (a staircase in four, one per style), the first being the object itself, and each could be placed as it is:
            // windows, doors and hung things on a wall, the rest on the floor.
            Assert.All(objects, o =>
            {
                Assert.Equal(o.Shape == ItemShape.Staircase ? 4 : 3, o.Variants!.Count);
                Assert.Equal(o.Variants.Count, o.Variants.Select(v => v.Key).Distinct().Count());
                Assert.Equal((o.Label, o.Shape, o.Width, o.Depth, o.Height, o.Form), (o.Variants[0].Label, o.Variants[0].Shape, o.Variants[0].Width, o.Variants[0].Depth, o.Variants[0].Height, o.Variants[0].Form));
                Assert.All(o.Variants, v => _ = new PlanItem(v.Label, v.Shape, 0, 0, v.Width, v.Depth, v.Height, 0, o.Color,
                    v.Shape.IsOnWall() ? (int)PlanWall.Back : null, v.Shape is ItemShape.Window || v.Shape.IsMounted() ? v.Elevation : 0, v.Form));
            });
        });
        var sofa = catalog.ForRoom(RoomType.LivingRoom).Single(o => o.Key == "sofa");

        Assert.Equal(ItemShape.Sofa, sofa.Shape);
        Assert.Contains(sofa.Variants!, v => v.Name == "L-shaped" && v.Form == ItemForm.LShaped);
        Assert.Contains(sofa.Variants!, v => v.Name == "P-shaped" && v.Form == ItemForm.PShaped);
        // Each room's names are unique, so an object on the plan tells which variation it is.
        Assert.All(Enum.GetValues<RoomType>(), type =>
        {
            // Up to five distinct decorations per object, each valid on a plan object.
            Assert.All(catalog.ForRoom(type), o => Assert.True(o.Decorations!.Count is 0 or 5 && new ItemDecorations(o.Decorations).Names.Count == o.Decorations.Count, o.Key));
            var labels = catalog.ForRoom(type).SelectMany(o => o.Variants!).Select(v => v.Label).ToList();

            Assert.Equal(labels.Count, labels.Distinct().Count());
        });
    }

    [Fact]
    public void Objects_are_stored_and_read_back()
    {
        IReadOnlyList<PlanItem> items = [Sofa(), new PlanItem("rug", ItemShape.Rug, 200, 250, 200, 300, 1, 90, HexColor.Parse("#D8C3A5"))];

        var json = (string)PlanItemsJson.Converter.ConvertToProvider(items)!;
        var back = (IReadOnlyList<PlanItem>)PlanItemsJson.Converter.ConvertFromProvider(json)!;

        Assert.Equal(items, back);
        Assert.Contains("\"shape\":\"Rug\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_fake_ai_reads_the_kind_size_and_color_from_the_words()
    {
        var table = (await new FakeRoomBuilderAi(NoDelay).DescribeObjectAsync(RoomType.LivingRoom, "A round oak coffee table, 90 cm", CancellationToken.None)).Value;

        Assert.Equal((ItemShape.Table, 90.0, "#B8864B"), (table.Shape, table.Width, table.Color.Value));
        Assert.Equal(ItemShape.Box, (await new FakeRoomBuilderAi(NoDelay).DescribeObjectAsync(RoomType.Kitchen, "something", CancellationToken.None)).Value.Shape);
    }

    [Fact]
    public void Windows_and_doors_go_on_a_wall_and_must_fit_on_it()
    {
        var white = HexColor.Parse("#F4F1EA");

        Assert.Throws<DomainException>(() => new PlanItem("window", ItemShape.Window, 100, 0, 120, 10, 140, 0, white));
        Assert.Throws<DomainException>(() => new PlanItem("sofa", ItemShape.Sofa, 100, 80, 220, 95, 85, 0, white, (int)PlanWall.Back));
        Assert.Throws<DomainException>(() => new PlanItem("door", ItemShape.Door, 100, 0, 90, 5, 210, 0, white, (int)PlanWall.Left, 20));
        var plan = NewPlan(width: 4, length: 3);

        // The left wall is the room's length (300 cm) long; the window's middle at 280 puts its end past it.
        var tooFar = new PlanItem("window", ItemShape.Window, 280, 0, 120, 10, 140, 0, white, (int)PlanWall.Left, 90);

        Assert.Throws<DomainException>(() => plan.Update("", 4, 3, 2.6, Wall, Floor, FloorType.Tiles, PlanWall.Left, [tooFar], Now));
        var tooHigh = new PlanItem("window", ItemShape.Window, 200, 0, 120, 10, 140, 0, white, (int)PlanWall.Back, 150);

        Assert.Throws<DomainException>(() => plan.Update("", 4, 3, 2.6, Wall, Floor, FloorType.Tiles, PlanWall.Left, [tooHigh], Now));
        Assert.Throws<DomainException>(() => plan.Update("", 4, 3, 2.6, Wall, Floor, (FloorType)99, PlanWall.Left, [], Now));

        var window = new PlanItem("window", ItemShape.Window, 200, 0, 120, 10, 140, 0, white, (int)PlanWall.Back, 90);

        plan.Update("", 4, 3, 2.6, Wall, Floor, FloorType.Tiles, PlanWall.Left, [window], Now);
        Assert.Equal((FloorType.Tiles, (int)PlanWall.Left, 300.0), (plan.FloorType, plan.View, plan.WallCentimetres((int)PlanWall.Left)));
    }

    [Fact]
    public void Windows_and_doors_are_stored_with_their_wall_and_height()
    {
        IReadOnlyList<PlanItem> items = [Sofa(), new PlanItem("window", ItemShape.Window, 150, 0, 120, 10, 140, 0, HexColor.Parse("#F4F1EA"), (int)PlanWall.Right, 90)];

        var json = (string)PlanItemsJson.Converter.ConvertToProvider(items)!;
        var back = (IReadOnlyList<PlanItem>)PlanItemsJson.Converter.ConvertFromProvider(json)!;

        Assert.Equal(items, back);
        Assert.Contains("\"wall\":1", json, StringComparison.Ordinal);
        // An object of an older plan, stored before walls existed, still reads.
        var old = (IReadOnlyList<PlanItem>)PlanItemsJson.Converter.ConvertFromProvider(
            """[{"label":"sofa","shape":"Sofa","x":200,"y":80,"width":220,"depth":95,"height":85,"rotation":0,"color":"#8A8580"}]""")!;

        Assert.Equal((null, 0.0), (old[0].Wall, old[0].Elevation));
    }

    [Fact]
    public void The_prompt_gives_the_exact_sizes_and_places_as_the_photo_sees_them()
    {
        var plan = NewPlan();
        var window = new PlanItem("window", ItemShape.Window, 100, 0, 120, 10, 140, 0, HexColor.Parse("#F4F1EA"), (int)PlanWall.Back, 90);
        var door = new PlanItem("door", ItemShape.Door, 150, 0, 90, 5, 210, 0, HexColor.Parse("#F4F1EA"), (int)PlanWall.Front);
        var sideWindow = new PlanItem("side window", ItemShape.Window, 400, 0, 120, 10, 140, 0, HexColor.Parse("#F4F1EA"), (int)PlanWall.Left, 90);
        var armchair = new PlanItem("armchair", ItemShape.Chair, 200, 480, 80, 80, 90, 0, HexColor.Parse("#D9A93A"));

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Parquet, PlanWall.Back, [Sofa(210, 60), window, door, sideWindow, armchair], Now);

        var text = PlanPrompt.Write(plan);

        Assert.Contains("realistic photograph of the same living room interior", text, StringComparison.Ordinal);
        Assert.Contains("keep the rest of the room empty", text, StringComparison.Ordinal);
        Assert.Contains("400 cm wide from the left wall to the right wall, 500 cm deep from the camera to the far wall, and 260 cm from floor to ceiling", text, StringComparison.Ordinal);
        Assert.Contains("herringbone wooden parquet in tan (#B89B7A)", text, StringComparison.Ordinal);
        Assert.Contains("1. warm grey (#8A8580) sofa: middle 210 cm from the left wall and 60 cm from the far wall, 220 × 95 × 85 cm, facing the camera.", text, StringComparison.Ordinal);
        Assert.Contains("off-white (#F4F1EA) window, on the far wall, its middle 100 cm from the left wall, 120 cm wide and 140 cm high, its bottom 90 cm above the floor", text, StringComparison.Ordinal);
        Assert.Contains("off-white (#F4F1EA) side window, on the left wall, its middle 100 cm from the far wall", text, StringComparison.Ordinal);
        // The door is on the wall behind the camera and the armchair right in front of it, so the photo can't show them.
        Assert.DoesNotContain("(#F4F1EA) door", text, StringComparison.Ordinal);
        Assert.DoesNotContain("armchair", text, StringComparison.Ordinal);

        // Looking at the left wall: the plan's back wall is on the photo's right, and the sofa (facing the plan's front) faces left.
        // The first sofa is clipped on the right and the second is whole. The middle camera also sees part of the near-side door.
        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Parquet, PlanWall.Left, [Sofa(210, 60), Sofa(120, 250), window, door, sideWindow], Now);
        var sideways = PlanPrompt.Write(plan);

        Assert.Contains("500 cm wide from the left wall to the right wall, 400 cm deep", sideways, StringComparison.Ordinal);
        Assert.Contains("1. warm grey (#8A8580) sofa: middle 440 cm from the left wall and 210 cm from the far wall, 95 × 220 × 85 cm, facing left, partly cut off by the right edge of the photo;", sideways, StringComparison.Ordinal);
        Assert.Contains("2. warm grey (#8A8580) sofa: middle 250 cm from the left wall and 120 cm from the far wall, 95 × 220 × 85 cm, facing left.", sideways, StringComparison.Ordinal);
        Assert.Contains("off-white (#F4F1EA) window, on the right wall, its middle 100 cm from the far wall, 120 cm wide and 140 cm high, its bottom 90 cm above the floor", sideways, StringComparison.Ordinal);
        Assert.Contains("off-white (#F4F1EA) side window, on the far wall, its middle 400 cm from the left wall", sideways, StringComparison.Ordinal);
        Assert.Contains("off-white (#F4F1EA) door, on the left wall, its middle 250 cm from the far wall", sideways, StringComparison.Ordinal);
        Assert.Equal("living room", PlanPrompt.Words(nameof(RoomType.LivingRoom)));
    }

    [Fact]
    public void The_prompt_names_new_colors_style_trims_and_the_details_photos_lose()
    {
        var plan = NewPlan(width: 8);
        var range = new PlanItem("color range cooker", ItemShape.Box, 100, 40, 100, 62, 91, 0, HexColor.Parse("#6B2E2E"), style: "ArtDeco");
        var fridge = new PlanItem("color French-door fridge", ItemShape.Box, 250, 40, 91, 72, 180, 0, HexColor.Parse("#3F4F3F"));
        var armoire = new PlanItem("arched entry armoire", ItemShape.Box, 400, 40, 110, 45, 215, 0, HexColor.Parse("#C9A27E"), style: "ArtDeco");
        var sofa = new PlanItem("curved barrel sofa", ItemShape.Sofa, 560, 60, 220, 110, 76, 0, HexColor.Parse("#D9B8B0"));
        var station = new PlanItem("stone-top folding station", ItemShape.Box, 700, 40, 160, 65, 92, 0, HexColor.Parse("#A8B89A"));

        plan.Update("", 8, 5, 2.6, Wall, Floor, FloorType.Parquet, PlanWall.Back, [range, fridge, armoire, sofa, station], Now);

        var text = PlanPrompt.Write(plan);

        Assert.Contains("burgundy (#6B2E2E)", text, StringComparison.Ordinal);
        Assert.Contains("dark green (#3F4F3F)", text, StringComparison.Ordinal);
        Assert.Contains("dusty pink (#D9B8B0)", text, StringComparison.Ordinal);
        Assert.Contains("Wherever the arched entry armoire shows legs, feet, handles or a frame, they are polished brass gold.", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Wherever the color range cooker", text, StringComparison.Ordinal);
        Assert.Contains("Each door of the arched entry armoire has its own tall arched panel", text, StringComparison.Ordinal);
        Assert.Contains("narrow vertical channels", text, StringComparison.Ordinal);
        Assert.Contains("no sink, basin or tap", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_description_must_be_given_and_short()
    {
        var plan = NewPlan();

        _plans.Add(plan);
        var describe = new DescribePlanObject(_plans, new FixedUser("user-1"), Ai());

        Assert.Equal(DesignApp.Application.Constants.Messages.ObjectDescription, (await describe.HandleAsync(plan.Id, "  ", CancellationToken.None))!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.ObjectDescription, (await describe.HandleAsync(plan.Id, new string('x', 301), CancellationToken.None))!.Error);
        Assert.True((await describe.HandleAsync(plan.Id, "a lamp", CancellationToken.None))!.Succeeded);
        Assert.Null(await new DescribePlanObject(_plans, new FixedUser("someone-else"), Ai()).HandleAsync(plan.Id, "a lamp", CancellationToken.None));
    }

    [Fact]
    public async Task A_room_started_from_a_design_puts_its_photos_there_and_only_in_the_users_own_design_with_room()
    {
        var clock = new FixedClock(Now);
        var create = new CreatePlan(_plans, new FixedUser("user-1"), clock, new EmbeddedObjectCatalog(), new PlanDesigns(_designs, _plans, clock));
        var design = Design.Create(UnitTests.Domain.RoomTests.UploadedRoom(), "user-1", "Flat", null, Now);
        var theirs = Design.Create(UnitTests.Domain.RoomTests.UploadedRoom("someone-else"), "someone-else", "Theirs", null, Now);
        var full = Design.Create(UnitTests.Domain.RoomTests.UploadedRoom(), "user-1", "Full", null, Now);

        for (var i = 1; i < Designs.MaxRooms; i++)
        {
            full.AddRoom(UnitTests.Domain.RoomTests.UploadedRoom(), Now);
        }

        _designs.Add(design);
        _designs.Add(theirs);
        _designs.Add(full);
        var made = await create.HandleAsync(new NewPlan("", RoomType.LivingRoom, 4, 5, 2.6, Wall, Floor, FloorType.Wood, AiMode.Fake, true, DesignId: design.Id), CancellationToken.None);

        Assert.True(made.Succeeded, made.Error);
        var photo = await Generator().HandleAsync(made.Value.Id, new PlanPhotoRequest(TestImages.Create(1280, 960), PhotoStyle.AsBuilt), new PhotoRun(null, null), CancellationToken.None);
        var refusedTheirs = await create.HandleAsync(new NewPlan("", RoomType.Bedroom, 4, 4, 2.6, Wall, Floor, FloorType.Wood, AiMode.Fake, true, DesignId: theirs.Id), CancellationToken.None);
        var refusedFull = await create.HandleAsync(new NewPlan("", RoomType.Bedroom, 4, 4, 2.6, Wall, Floor, FloorType.Wood, AiMode.Fake, true, DesignId: full.Id), CancellationToken.None);

        // The plan is the design's from the start, and its first photo's room goes there (not into a design of its own).
        Assert.Equal(design.Id, made.Value.DesignId);
        Assert.True(photo!.Succeeded, photo.Error);
        Assert.Equal(2, design.Rooms.Count);
        Assert.Contains(design.Rooms, r => r.RoomId == photo.Value.Id);
        Assert.Equal(DesignApp.Application.Constants.Messages.PlanDesignMissing, refusedTheirs.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.PlanDesignAlreadyFull("Full"), refusedFull.Error);
    }

    [Fact]
    public async Task With_the_3D_views_masks_the_photos_colors_are_brought_back_to_the_plan_and_without_them_kept()
    {
        var plan = NewPlan();
        var guide = TestImages.Create(1280, 960, SKEncodedImageFormat.Png);
        // The sofa (mask id 1) fills the red quarter; the wall is the rest.
        var masks = Masks(1280, 960);
        var generate = Generator(images: new DarkeningImageGenerator());

        _plans.Add(plan);
        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [Sofa()], Now);
        var corrected = (await generate.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, MasksPng: masks), new PhotoRun(null, null), CancellationToken.None))!.Value;
        var kept = (await generate.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt), new PhotoRun(null, null), CancellationToken.None))!.Value;
        var tooLarge = await generate.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, MasksPng: new byte[DesignApp.Application.Constants.Builder.MaxMasksBytes + 1]),
            new PhotoRun(null, null), CancellationToken.None);
        var red = Pixel(_storage.Files[corrected.PhotoKey].Content, 0.25, 0.25);
        var blue = Pixel(_storage.Files[corrected.PhotoKey].Content, 0.75, 0.75);
        var dark = Pixel(_storage.Files[kept.PhotoKey].Content, 0.25, 0.25);

        // The darkened sofa and wall come back to the 3D view's red and blue; without masks the photo stays dark.
        Assert.InRange(Math.Abs(red.Red - TestImages.Red.Red), 0, 8);
        Assert.InRange(Math.Abs(blue.Blue - TestImages.Blue.Blue), 0, 8);
        Assert.InRange(dark.Red, 0, TestImages.Red.Red * 0.7);
        Assert.Equal(DesignApp.Application.Constants.Messages.PhotoMasks, tooLarge!.Error);
    }

    /// <summary>Object masks for <see cref="TestImages.Create"/>: object 1 in its red quarter, the walls elsewhere.</summary>
    /// <param name="width">Their width.</param>
    /// <param name="height">Their height.</param>
    private static byte[] Masks(int width, int height)
    {
        using var bitmap = new SKBitmap(width, height);

        using (var canvas = new SKCanvas(bitmap))
        {
            using var paint = new SKPaint { Color = new SKColor(1, 1, 1) };

            canvas.Clear(new SKColor(251, 251, 251));
            canvas.DrawRect(0, 0, width / 2f, height / 2f, paint);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        return data.ToArray();
    }

    /// <summary>A stored photo's pixel at shares of its width and height.</summary>
    /// <param name="photo">The photo.</param>
    /// <param name="across">How far across.</param>
    /// <param name="down">How far down.</param>
    private static SKColor Pixel(byte[] photo, double across, double down)
    {
        using var bitmap = SKBitmap.Decode(photo);

        return bitmap.GetPixel((int)(bitmap.Width * across), (int)(bitmap.Height * down));
    }

    [Fact]
    public void Automatic_palette_controls_furniture_across_rooms_and_styles()
    {
        Assert.True(PhotoPalette.TryRead("#112233,#445566,#778899,#ABCDEF", out var colors));
        var surfaces = new HashSet<string>();
        foreach (var room in Enum.GetValues<RoomType>())
        {
            var plan = RoomPlan.Create(Guid.NewGuid(), "user-1", "", room, 4, 5, 2.6, Wall, Floor, FloorType.Wood, AiMode.Fake, Now);
            foreach (var style in Enum.GetValues<PhotoStyle>().Where(value => value != PhotoStyle.AsBuilt))
            {
                var prompt = Application.Constants.Builder.Prompt.Automatic(plan, style, colors!, false, null);
                Assert.Contains("palette takes priority", prompt, StringComparison.Ordinal);
                Assert.Contains("Dominant #112233 (60%)", prompt, StringComparison.Ordinal);
                Assert.Contains("Secondary #445566 (30%)", prompt, StringComparison.Ordinal);
                Assert.Contains("Accent #778899 (10%)", prompt, StringComparison.Ordinal);
                Assert.Contains($"Keep walls {Wall} and Wood flooring {Floor}", prompt, StringComparison.Ordinal);
                var dominant = prompt.Split("Dominant ")[1].Split("Secondary")[0];
                surfaces.Add(dominant);
                if (room == RoomType.DiningRoom)
                {
                    Assert.Contains("full dining tabletop, chair backs and seats", dominant, StringComparison.Ordinal);
                    Assert.Contains("Secondary #445566 (30%) on the table base and chair frames", prompt, StringComparison.Ordinal);
                }
                else
                {
                    Assert.DoesNotContain("dining tabletop", prompt, StringComparison.Ordinal);
                }
            }
        }

        Assert.Equal(Enum.GetValues<RoomType>().Length, surfaces.Count);
    }

    [Fact]
    public async Task Automatic_design_furnishes_an_empty_shell_only_with_a_style_and_palette()
    {
        var plan = NewPlan();
        _plans.Add(plan);
        var images = new RecordingImageGenerator();
        var generate = Generator(images: images);
        var request = new PlanPhotoRequest(TestImages.Create(800, 600, SKEncodedImageFormat.Png), PhotoStyle.Japandi);
        var run = new PhotoRun(null, null, Look: PhotoLook.Automatic);

        var missing = await generate.HandleAsync(plan.Id, request, run, CancellationToken.None);
        Assert.False(missing!.Succeeded);
        Assert.True(PhotoPalette.TryRead("#112233,#445566,#778899,#ABCDEF", out var colors));
        run = run with { Palette = colors };
        var original = await generate.HandleAsync(plan.Id, request with { Style = PhotoStyle.AsBuilt }, run, CancellationToken.None);
        Assert.False(original!.Succeeded);
        Assert.Empty(images.Calls);

        var outside = request with { Boxes = [new ItemBox(int.MaxValue, 0.1, 0.2, 0.3, 0.4)] };
        var rejected = await generate.HandleAsync(plan.Id, outside, run, CancellationToken.None);
        Assert.Equal(DesignApp.Application.Constants.Messages.PhotoBoxes, rejected!.Error);
        Assert.Empty(images.Calls);

        var measured = StarterLayout.For(plan.RoomType, plan.Width, plan.Length, plan.Height,
            new EmbeddedObjectCatalog().ForRoom(plan.RoomType), colors);
        var sofa = measured.Select((item, index) => (item, index)).First(row => row.item.Label == "three-seat sofa");
        var framed = request with { Boxes = [new ItemBox(sofa.index, 0.1, 0.2, 0.3, 0.4, true)] };
        var made = await generate.HandleAsync(plan.Id, framed, run, CancellationToken.None);
        Assert.True(made!.Succeeded, made.Error);
        var call = Assert.Single(images.Calls);
        Assert.Null(call.Boxes);
        Assert.Contains("living room", call.Prompt, StringComparison.Ordinal);
        Assert.Contains("measured 3D guide", call.Prompt, StringComparison.Ordinal);
        Assert.Contains("three-seat sofa 220×95×", call.Prompt, StringComparison.Ordinal);
        Assert.Contains("unlisted coffee table", call.Prompt, StringComparison.Ordinal);
        Assert.Contains("Japandi", call.Prompt, StringComparison.Ordinal);
        Assert.Contains("#ABCDEF", call.Prompt, StringComparison.Ordinal);
        Assert.Contains("Do not zoom", call.Prompt, StringComparison.Ordinal);
        Assert.Contains("three-seat sofa: [10, 20, 30, 40] (partly hidden)", call.Prompt, StringComparison.Ordinal);
        Assert.Empty(plan.Items);
    }

    [Fact]
    public async Task Centered_automatic_kitchen_finishes_the_registered_photo_with_the_same_palette()
    {
        var plan = RoomPlan.Create(Guid.NewGuid(), "user-1", "", RoomType.Kitchen, 6, 6.5, 2.7,
            Wall, Floor, FloorType.Tiles, AiMode.Fake, Now);
        _plans.Add(plan);
        Assert.True(PhotoPalette.TryRead("#B3BDA7,#C39F76,#597665,#51463C", out var palette));
        var catalog = new EmbeddedObjectCatalog();
        var laidOut = StarterLayout.For(plan.RoomType, plan.Width, plan.Length, plan.Height, catalog.ForRoom(plan.RoomType), palette);
        var index = laidOut.Select((item, i) => (item, i)).Single(row => row.item.Label == "kitchen island").i;
        var guide = KitchenAlignmentTests.Kitchen(170, 342);
        var box = new ItemBox(index, 170d / 512, 165d / 384, 342d / 512, 235d / 384);
        var request = new PlanPhotoRequest(guide, PhotoStyle.Modern, Boxes: [box]);
        var recording = new RecordingImageGenerator();
        var generate = Generator(images: recording, alignment: new SkiaKitchenPhotoAlignment());
        var run = new PhotoRun(null, null, Ai: AiMode.Real, Look: PhotoLook.Automatic, Palette: palette);

        var made = await generate.HandleAsync(plan.Id, request, run, CancellationToken.None);

        Assert.True(made!.Succeeded, made.Error);
        Assert.Equal(2, recording.Calls.Count);
        Assert.Equal(guide, recording.References[1]);
        Assert.Contains("already aligned", recording.Calls[1].Prompt, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("#B3BDA7", recording.Calls[1].Prompt, StringComparison.Ordinal);
        Assert.Contains("#C39F76", recording.Calls[1].Prompt, StringComparison.Ordinal);
        Assert.Contains("Modern", recording.Calls[1].Prompt, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(plan.Items);
    }

    [Theory]
    [InlineData(0, ViewCorner.Left, "36 degrees right")]
    [InlineData(0, ViewCorner.Right, "36 degrees left")]
    [InlineData(1, ViewCorner.None, "90 degrees right")]
    [InlineData(2, ViewCorner.None, "opposite direction")]
    [InlineData(3, ViewCorner.None, "90 degrees left")]
    public async Task Later_automatic_views_follow_the_guide_camera(int wall, ViewCorner corner, string turn)
    {
        var plan = NewPlan();
        _plans.Add(plan);
        var images = new RecordingImageGenerator();
        var generate = Generator(images: images);
        var front = new PlanShot(0, ViewCorner.None);
        var request = new PlanPhotoRequest(TestImages.Create(800, 600, SKEncodedImageFormat.Png), PhotoStyle.Modern, Shot: front);
        Assert.True(PhotoPalette.TryRead("#112233,#445566,#778899,#ABCDEF", out var colors));
        var run = new PhotoRun(null, null, Look: PhotoLook.Automatic, Palette: colors);
        var first = await generate.HandleAsync(plan.Id, request, run, CancellationToken.None);
        Assert.True(first!.Succeeded, first.Error);
        Assert.DoesNotContain("image 2", images.Calls[0].Prompt, StringComparison.Ordinal);

        run = run with { RoomId = first.Value.Id, ReferenceShot = front };
        var next = request with { Shot = new PlanShot(wall, corner) };
        var invalid = await generate.HandleAsync(plan.Id, next, run with { ReferenceShot = new PlanShot(-1, corner) }, CancellationToken.None);
        Assert.False(invalid!.Succeeded);
        Assert.Single(images.Calls);
        var result = await generate.HandleAsync(plan.Id, next, run, CancellationToken.None);
        Assert.True(result!.Succeeded, result.Error);
        Assert.NotNull(images.References[1]);
        Assert.Contains(turn, images.Calls[1].Prompt, StringComparison.Ordinal);
        Assert.Contains("Never copy image 2's composition", images.Calls[1].Prompt, StringComparison.Ordinal);
        Assert.Contains("Dominant #112233", images.Calls[1].Prompt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_direct_render_saves_each_view_without_calling_the_image_model()
    {
        var plan = NewPlan();
        var images = new RecordingImageGenerator();
        var generate = Generator(images: images);
        var guide = TestImages.Create(1600, 1200, SKEncodedImageFormat.Png);
        var other = TestImages.Create(1280, 960, SKEncodedImageFormat.Png);
        using var source = new MemoryStream(guide);
        var expected = new SkiaPhotoProcessor().Process(source).Value.Content;

        _plans.Add(plan);
        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [Sofa()], Now);

        var first = await generate.HandleAsync(plan.Id,
            new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, Shot: new PlanShot(0, ViewCorner.Left)),
            new PhotoRun(null, "Left", Look: PhotoLook.Render, Ai: AiMode.Real), CancellationToken.None);

        Assert.True(first!.Succeeded, first.Error);
        var room = first.Value;
        var second = await generate.HandleAsync(plan.Id,
            new PlanPhotoRequest(other, PhotoStyle.AsBuilt, Shot: new PlanShot(0, ViewCorner.Right)),
            new PhotoRun(room.Id, "Right", Look: PhotoLook.Render, Ai: AiMode.Real), CancellationToken.None);

        Assert.True(second!.Succeeded, second.Error);
        Assert.Equal(room.Id, second.Value.Id);
        Assert.Empty(images.Calls);
        Assert.Equal(expected, _storage.Files[room.PhotoKey].Content);
        Assert.Equal((1600, 1200), (room.Width, room.Height));
        Assert.Equal(2, _rooms.Takes.Count);
    }

    [Fact]
    public async Task Generating_makes_a_photo_and_a_new_room_with_the_plans_ai()
    {
        var plan = NewPlan();

        _plans.Add(plan);
        var generate = Generator();
        var guide = TestImages.Create(1280, 960);

        Assert.Equal(DesignApp.Application.Constants.Messages.EmptyPlan, (await generate.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt), new PhotoRun(null, null), CancellationToken.None))!.Error);
        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [Sofa()], Now);
        Assert.Equal(DesignApp.Application.Constants.Messages.GuideImage, (await generate.HandleAsync(plan.Id, new PlanPhotoRequest([], PhotoStyle.AsBuilt), new PhotoRun(null, null), CancellationToken.None))!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.UnknownPhotoStyle, (await generate.HandleAsync(plan.Id, new PlanPhotoRequest(guide, (PhotoStyle)99), new PhotoRun(null, null), CancellationToken.None))!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.PhotoInstructions,
            (await generate.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.Boho, Instructions: new string('x', 501)), new PhotoRun(null, null), CancellationToken.None))!.Error);

        var made = await generate.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt), new PhotoRun(null, null), CancellationToken.None);

        Assert.True(made!.Succeeded, made.Error);
        var room = made.Value;

        Assert.Equal((AiMode.Fake, 1280), (room.AiMode, room.Width));
        Assert.True(_storage.Files.ContainsKey(room.PhotoKey));
        Assert.Null(await Generator("someone-else").HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt), new PhotoRun(null, null), CancellationToken.None));

        // One call, decorations or not: the 3D view and the prompt, which names each object's decorations with it.
        var images = new RecordingImageGenerator();
        var cushioned = new PlanItem("sofa", ItemShape.Sofa, 200, 80, 220, 95, 85, 0, HexColor.Parse("#8A8580"), decorations: new ItemDecorations(["cushions", "throw blanket"]));

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [cushioned], Now);
        Assert.True((await Generator(images: images).HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.Boho), new PhotoRun(null, null), CancellationToken.None))!.Succeeded);
        var (image, prompt, seed, boxes) = Assert.Single(images.Calls);

        Assert.Null(boxes);
        Assert.Same(guide, image);
        Assert.Null(seed);
        // A seed makes the photo repeatable, for comparing changes fairly; it can't be negative.
        Assert.True((await Generator(images: images).HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.Boho, Seed: 42), new PhotoRun(null, null), CancellationToken.None))!.Succeeded);
        Assert.Equal(42, images.Calls[^1].Seed);
        // Object boxes go to the image model with each object described with its real size and how this view sees it (so
        // it isn't drawn to fill a box seen at an angle); boxes off the plan or the picture are refused.
        Assert.True((await Generator(images: images).HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.Boho, Boxes: [new ItemBox(0, 0.1, 0.4, 0.6, 0.9)]), new PhotoRun(null, null), CancellationToken.None))!.Succeeded);
        var box = Assert.Single(images.Calls[^1].Boxes!);

        Assert.Equal(("object1", "warm grey (#8A8580) sofa, 220 by 95 cm, facing the camera, decorated with cushions and throw blanket", 0.1, 0.9),
            (box.Label, box.Description, box.Left, box.Bottom));

        foreach (var bad in new[] { new ItemBox(1, 0.1, 0.4, 0.6, 0.9), new ItemBox(0, 0.6, 0.4, 0.1, 0.9), new ItemBox(0, -0.1, 0.4, 0.6, 1.2) })
        {
            Assert.Equal(DesignApp.Application.Constants.Messages.PhotoBoxes, (await generate.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, Boxes: [bad]), new PhotoRun(null, null), CancellationToken.None))!.Error);
        }

        Assert.Equal(DesignApp.Application.Constants.Messages.PhotoSeed, (await generate.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, Seed: -1), new PhotoRun(null, null), CancellationToken.None))!.Error);
        Assert.Contains("facing the camera, decorated with cushions and throw blanket", prompt, StringComparison.Ordinal);
        // A photo of another view (several can be made at once) is written from that view, and the plan keeps its own.
        Assert.True((await Generator(images: images).HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.Boho, Shot: new PlanShot((int)PlanWall.Front, ViewCorner.Left)), new PhotoRun(null, null), CancellationToken.None))!.Succeeded);
        Assert.Contains("near left corner", images.Calls[^1].Prompt, StringComparison.Ordinal);
        Assert.Equal((0, ViewCorner.None), (plan.View, plan.Corner));

        foreach (var bad in new[] { new PlanShot(4, ViewCorner.None), new PlanShot(-1, ViewCorner.None), new PlanShot(0, (ViewCorner)9) })
        {
            Assert.Equal(DesignApp.Application.Constants.Messages.PhotoShot, (await generate.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, Shot: bad), new PhotoRun(null, null), CancellationToken.None))!.Error);
        }
    }

    [Fact]
    public async Task A_runs_later_photos_copy_the_objects_from_its_first_photo()
    {
        var plan = NewPlan();
        var images = new RecordingImageGenerator();
        var guide = TestImages.Create(1280, 960);
        var otherView = TestImages.Create(1024, 768);
        var here = new ItemBox(0, 0.1, 0.4, 0.6, 0.9);
        var there = new ItemBox(0, 0.5, 0.3, 0.9, 0.8);

        _plans.Add(plan);
        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [Sofa()], Now);
        var first = (await Generator(images: images).HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, Seed: 7, Boxes: [there]), new PhotoRun(null, "back"), CancellationToken.None))!.Value;
        var second = await Generator(images: images).HandleAsync(plan.Id, new PlanPhotoRequest(otherView, PhotoStyle.AsBuilt, Seed: 7, Boxes: [here], Shot: new PlanShot((int)PlanWall.Front, ViewCorner.None)), new PhotoRun(first.Id, "front", null, [there]), CancellationToken.None);
        var copied = Assert.Single(images.Calls[1].Boxes!);

        // The first photo has no reference; the second takes the first as it was made, and copies the sofa from its box there.
        Assert.True(second!.Succeeded, second.Error);
        Assert.Null(images.References[0]);
        Assert.Equal(_storage.Files[Assert.Single(_rooms.Takes, t => t.Note == "back").Key].Content, images.References[1]);
        Assert.Equal(new SourceBox(0.5, 0.3, 0.9, 0.8), copied.FromReference);
        Assert.Equal((0.1, 0.9), (copied.Left, copied.Bottom));
        Assert.Contains("The second image is a photograph of this same room", images.Calls[1].Prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("second image", images.Calls[0].Prompt, StringComparison.Ordinal);
        Assert.Equal(7, images.Calls[1].Seed);
        // Reference boxes off the plan are refused like the others.
        Assert.Equal(DesignApp.Application.Constants.Messages.PhotoBoxes, (await Generator(images: images).HandleAsync(plan.Id, new PlanPhotoRequest(otherView, PhotoStyle.AsBuilt, Boxes: [here]), new PhotoRun(first.Id, "bad", null, [new ItemBox(3, 0.1, 0.1, 0.2, 0.2)]), CancellationToken.None))!.Error);
    }

    [Fact]
    public async Task A_realistic_run_is_described_as_a_photograph_without_hex_codes_or_render_wording()
    {
        var plan = NewPlan();
        var images = new RecordingImageGenerator();
        var here = new ItemBox(0, 0.1, 0.4, 0.6, 0.9);

        _plans.Add(plan);
        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [Sofa()], Now);
        var exact = PlanPrompt.Write(plan);
        var realistic = PlanPrompt.Write(plan, look: PhotoLook.Realistic);
        var first = (await Generator(images: images).HandleAsync(plan.Id, new PlanPhotoRequest(TestImages.Create(1280, 960), PhotoStyle.AsBuilt, Boxes: [here]),
            new PhotoRun(null, "back", Look: PhotoLook.Realistic), CancellationToken.None))!.Value;
        var second = await Generator(images: images).HandleAsync(plan.Id, new PlanPhotoRequest(TestImages.Create(1024, 768), PhotoStyle.AsBuilt, Boxes: [here], Shot: new PlanShot((int)PlanWall.Front, ViewCorner.None)), new PhotoRun(first.Id, "front", null, [here], PhotoLook.Realistic), CancellationToken.None);

        // The colors are named without their codes, and the 3D view is only a layout sketch, never "the render".
        Assert.Contains("(#", exact, StringComparison.Ordinal);
        Assert.DoesNotContain("(#", realistic, StringComparison.Ordinal);
        Assert.DoesNotContain("render", realistic, StringComparison.OrdinalIgnoreCase);
        Assert.StartsWith("Photorealistic real-estate interior photograph", realistic, StringComparison.Ordinal);
        Assert.Contains("sofa", realistic, StringComparison.Ordinal);
        Assert.Equal(realistic, images.Calls[0].Prompt);
        // The run's later photo copies every object from the first, as an Exact run's does.
        Assert.True(second!.Succeeded, second.Error);
        Assert.NotNull(images.References[1]);
        Assert.Contains("The second image is a photograph of this same room taken from another camera position", images.Calls[1].Prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("(#", images.Calls[1].Prompt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Product_references_pack_only_the_visible_product_and_keep_the_target_box()
    {
        var plan = NewPlan();
        var images = new RecordingImageGenerator();
        var generator = Generator(images: images);
        var guide = TestImages.Create(1024, 768);
        var sofa = new ItemBox(0, 0.1, 0.4, 0.5, 0.8);
        var bookcase = new ItemBox(1, 0.7, 0.2, 0.9, 0.8);
        var target = new ItemBox(0, 0.25, 0.35, 0.75, 0.9);
        var shelf = new PlanItem("bookshelf", ItemShape.Box, 280, 50, 80, 35, 185, 0, Floor);
        var later = new PlanShot((int)PlanWall.Back, ViewCorner.None);

        _plans.Add(plan);
        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [Sofa(), shelf], Now);
        var first = (await generator.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, Seed: 7, Boxes: [sofa, bookcase]),
            new PhotoRun(null, "back", Look: PhotoLook.Realistic, ProductReferences: true), CancellationToken.None))!.Value;
        var second = await generator.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, Seed: 7, Boxes: [target], Shot: later),
            new PhotoRun(first.Id, "side", ReferenceBoxes: [sofa, bookcase], Look: PhotoLook.Realistic, ProductReferences: true), CancellationToken.None);
        var copied = Assert.Single(images.Calls[1].Boxes!);

        Assert.True(second!.Succeeded, second.Error);
        Assert.Null(images.References[0]);
        Assert.NotNull(copied.FromReference);
        Assert.NotEqual(new SourceBox(sofa.Left, sofa.Top, sofa.Right, sofa.Bottom), copied.FromReference);
        Assert.Equal((target.Left, target.Top, target.Right, target.Bottom), (copied.Left, copied.Top, copied.Right, copied.Bottom));
        Assert.Contains("contact sheet", images.Calls[1].Prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("bookshelf", images.Calls[1].Prompt, StringComparison.OrdinalIgnoreCase);
        using var sheet = SkiaSharp.SKBitmap.Decode(images.References[1]!);
        Assert.Equal((256, 256), (sheet.Width, sheet.Height));

        var fallback = await generator.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, Seed: 7, Boxes: [target], Shot: later),
            new PhotoRun(first.Id, "crop at edge", ReferenceBoxes: [sofa with { Left = 0 }, bookcase], Look: PhotoLook.Realistic, ProductReferences: true), CancellationToken.None);

        Assert.True(fallback!.Succeeded, fallback.Error);
        Assert.Null(images.References[2]);
        Assert.Null(Assert.Single(images.Calls[2].Boxes!).FromReference);
        Assert.DoesNotContain("contact sheet", images.Calls[2].Prompt, StringComparison.Ordinal);
        var blocked = await generator.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, Seed: 7, Boxes: [target, bookcase with { Occluded = true }], Shot: later),
            new PhotoRun(first.Id, "blocked shelf", ReferenceBoxes: [sofa, bookcase], Look: PhotoLook.Realistic), CancellationToken.None);

        Assert.True(blocked!.Succeeded, blocked.Error);
        Assert.NotNull(Assert.Single(images.Calls[3].Boxes!).FromReference);
        Assert.Contains("Foreground furniture overlaps bookshelf", images.Calls[3].Prompt, StringComparison.Ordinal);
        Assert.Contains("only the fragments visible", images.Calls[3].Prompt, StringComparison.Ordinal);

    }

    [Fact]
    public void Product_cutout_removes_a_shadowed_wall_including_the_gaps()
    {
        using var bitmap = new SKBitmap(100, 100);
        using var canvas = new SKCanvas(bitmap);
        using var gradient = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(100, 0),
            [new SKColor(230, 225, 219), new SKColor(179, 173, 166)], null, SKShaderTileMode.Clamp);
        using var background = new SKPaint { Shader = gradient };
        using var foreground = new SKPaint { Color = SKColors.SaddleBrown };

        canvas.DrawRect(0, 0, 100, 100, background);
        canvas.DrawRect(23, 8, 15, 84, foreground);
        canvas.DrawRect(62, 8, 15, 84, foreground);
        canvas.DrawRect(25, 32, 50, 20, foreground);
        canvas.Flush();
        using var image = SKImage.FromBitmap(bitmap);
        using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);
        var bytes = new SkiaProductCutout().Create(encoded.ToArray());

        Assert.NotNull(bytes);
        using var cutout = SKBitmap.Decode(bytes);

        Assert.Equal(0, cutout.GetPixel(10, 45).Alpha);
        Assert.Equal(0, cutout.GetPixel(48, 65).Alpha);
        Assert.Equal(SKColors.SaddleBrown, cutout.GetPixel(30, 45));
    }

    [Fact]
    public async Task Realistic_uploaded_product_uses_its_crop_for_both_camera_angles()
    {
        var products = new FakeProducts();
        var plan = NewPlan();
        var images = new RecordingImageGenerator();
        var generator = Generator(images: images, products: products);
        var guide = TestImages.Create(1024, 768);
        var productId = Guid.CreateVersion7();
        var product = UploadedProduct.Create(productId, "another-user", "tree shelf", ProductCategory.Storage,
            ItemShape.Box, 80, 35, 155, Wall, "painted wood", null, "product-crop", "product-source", new ProductSelection(0, 0, 1, 1), Now);
        var item = new PlanItem("tree shelf", ItemShape.Box, 200, 125, 80, 35, 155, 0, Wall, productId: productId);
        var firstBox = new ItemBox(0, 0.2, 0.25, 0.5, 0.7);
        var cornerBox = new ItemBox(0, 0.55, 0.28, 0.85, 0.74);

        products.Saved.Add(product);
        _storage.Files[product.ImageKey] = (TestImages.Create(80, 160), "image/png");
        _plans.Add(plan);
        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [item], Now);

        var first = await generator.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, Seed: 7, Boxes: [firstBox], Shot: new PlanShot((int)PlanWall.Back, ViewCorner.None)), new PhotoRun(null, "straight", Look: PhotoLook.Realistic), CancellationToken.None);

        Assert.True(first!.Succeeded, first.Error);
        var second = await generator.HandleAsync(plan.Id, new PlanPhotoRequest(guide, PhotoStyle.AsBuilt, Seed: 7, Boxes: [cornerBox], Shot: new PlanShot((int)PlanWall.Back, ViewCorner.Right)),
            new PhotoRun(first.Value.Id, "corner", ReferenceBoxes: [firstBox], Look: PhotoLook.Realistic), CancellationToken.None);

        Assert.True(second!.Succeeded, second.Error);
        Assert.Equal(images.References[0], images.References[1]);
        using var sheet = SKBitmap.Decode(images.References[1]!);
        Assert.Equal((256, 256), (sheet.Width, sheet.Height));
        var target = Assert.Single(images.Calls[1].Boxes!);

        Assert.Equal((cornerBox.Left, cornerBox.Top, cornerBox.Right, cornerBox.Bottom), (target.Left, target.Top, target.Right, target.Bottom));
        Assert.Contains("crop's floor, wall, shadows and original perspective", images.Calls[1].Prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("photograph of this same room", images.Calls[1].Prompt, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(PhotoLook.Exact)]
    [InlineData(PhotoLook.Realistic)]
    public void A_photograph_preserves_the_visible_construction_presets(PhotoLook look)
    {
        var plan = NewPlan();
        var rug = new PlanItem("rug", ItemShape.Rug, 200, 245, 220, 270, 1, 0, Floor, style: Styles.DiamondRug);
        var shelf = new PlanItem("bookshelf", ItemShape.Box, 60, 45, 80, 35, 185, 0, Floor, style: Styles.AsymmetricBookcase);
        var plant = new PlanItem("potted plant", ItemShape.Plant, 330, 55, 55, 55, 105, 0, Wall, style: Styles.RaisedPlanter);
        var tv = new PlanItem("wall TV", ItemShape.Picture, 215, 0, 115, 5, 65, 0, Wall, (int)PlanWall.Back, 105, style: Styles.SoundbarScreen);
        var hidden = new PlanItem("wall clock", ItemShape.Picture, 180, 0, 30, 3, 30, 0, Wall, (int)PlanWall.Front, 140, style: Styles.RomanClock);

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [rug, shelf, plant, tv, hidden], Now);
        var prompt = PlanPrompt.Write(plan, look: look);

        Assert.Contains("nine separate solid diamonds", prompt, StringComparison.Ordinal);
        Assert.Contains("dividers alternating left and right", prompt, StringComparison.Ordinal);
        Assert.Contains("four slim legs", prompt, StringComparison.Ordinal);
        Assert.Contains("soundbar directly below the screen", prompt, StringComparison.Ordinal);
        Assert.Contains("retain every plain wall", prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("Roman hour numerals", prompt, StringComparison.Ordinal);
        Assert.Contains("Every wall in view is one continuous surface", prompt, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(PhotoLook.Exact)]
    [InlineData(PhotoLook.Realistic)]
    public void A_view_without_windows_or_doors_never_names_them(PhotoLook look)
    {
        var plan = NewPlan();
        var window = new PlanItem("window", ItemShape.Window, 100, 0, 120, 10, 140, 0, Wall, (int)PlanWall.Back, 90);

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [Sofa()], Now);
        var bare = PlanPrompt.Write(plan, look: look);

        Assert.Contains("Every wall in view is one continuous surface", bare, StringComparison.Ordinal);
        Assert.DoesNotContain("door", bare, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("window", bare, StringComparison.OrdinalIgnoreCase);

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [Sofa(), window], Now);
        var windowed = PlanPrompt.Write(plan, look: look);

        Assert.DoesNotContain("Every wall in view is one continuous surface", windowed, StringComparison.Ordinal);
        Assert.Contains("casings around the doors and windows", windowed, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(PhotoLook.Exact)]
    [InlineData(PhotoLook.Realistic)]
    public void Kitchen_presets_keep_the_appliance_and_sink_configuration(PhotoLook look)
    {
        var plan = NewPlan();
        var cooker = new PlanItem("range cooker", ItemShape.Box, 85, 65, 90, 60, 90, 0,
            Floor, style: "GasCooker");
        var sink = new PlanItem("sink base cabinet with a double sink and tap", ItemShape.Box, 230, 65, 120, 60, 90, 0,
            Wall, style: Styles.BridgeSink);
        var cabinet = new PlanItem("upper cabinets", ItemShape.WallBox, 120, 0, 120, 35, 70, 0,
            Wall, (int)PlanWall.Back, 145, style: "FlutedEdgeFront");

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [cooker, sink, cabinet], Now);
        var prompt = PlanPrompt.Write(plan, look: look);

        Assert.Contains("range cooker with gas burners under separate cast grates", prompt, StringComparison.Ordinal);
        Assert.Contains("double sink", prompt, StringComparison.Ordinal);
        Assert.Contains("a bridge tap with two separate handles", prompt, StringComparison.Ordinal);
        Assert.Contains("vertically fluted fronts with edge pulls", prompt, StringComparison.Ordinal);
        Assert.Contains("Apply room-wide fittings only where a product has no local choice", prompt, StringComparison.Ordinal);
    }

    [Fact]
    public void Kitchen_guides_keep_wall_mounting_and_the_selected_stool_and_sink_parts()
    {
        var plan = NewPlan();
        var upper = new PlanItem("upper cabinet", ItemShape.WallBox, 120, 0, 60, 35, 70, 0,
            Wall, (int)PlanWall.Back, 145, style: Styles.HandlelessFront);
        var slab = new PlanItem("full-height marble slab wall", ItemShape.WallBox, 280, 0, 140, 2, 155, 0,
            Wall, (int)PlanWall.Back, 92);
        var stool = new PlanItem("horseshoe-back bar stool with oak legs", ItemShape.Chair, 260, 145, 50, 50, 100, 0,
            Floor, style: Styles.BoxFrameStool);
        var sink = new PlanItem("sink base cabinet with a double sink and tap", ItemShape.Box, 85, 65, 120, 60, 90, 0,
            Wall, style: Styles.BridgeSink);
        var pillar = new PlanItem("square pillar", ItemShape.Box, 185, 140, 35, 35, 260, 0, Wall);
        var shelf = new PlanItem("floating shelf with books", ItemShape.WallBox, 320, 0, 90, 22, 4, 0,
            Wall, (int)PlanWall.Back, 150, style: Styles.TierShelf);

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [upper, slab, stool, sink, pillar, shelf], Now);
        var prompt = PlanPrompt.Write(plan, look: PhotoLook.Realistic);

        Assert.Contains("attached to the wall at their shown heights", prompt, StringComparison.Ordinal);
        Assert.Contains("installed flush against the wall", prompt, StringComparison.Ordinal);
        Assert.Contains("continuous slab with one recessed finger channel", prompt, StringComparison.Ordinal);
        Assert.Contains("touches the floor and the ceiling", prompt, StringComparison.Ordinal);
        Assert.Contains("dark metal base with a wraparound footrest", prompt, StringComparison.Ordinal);
        Assert.Contains("exactly one bridge faucet", prompt, StringComparison.Ordinal);
        Assert.Contains("about 22 cm of clear vertical space", prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("with oak legs", prompt, StringComparison.Ordinal);
    }

    [Fact]
    public void A_side_on_bookcase_keeps_its_side_panel_instead_of_showing_the_front()
    {
        var plan = NewPlan();
        var shelf = new PlanItem("bookshelf", ItemShape.Box, 200, 125, 80, 35, 185, 90, Floor, style: Styles.AsymmetricBookcase);

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [shelf], Now);
        var prompt = PlanPrompt.Write(plan, look: PhotoLook.Realistic);

        Assert.Contains("visible side is a single solid panel", prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("dividers alternating", prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("offset dividers", prompt, StringComparison.Ordinal);
    }

    [Fact]
    public void Recessed_spotlights_remain_separate_and_an_open_niche_has_no_shelves()
    {
        var plan = NewPlan();
        var spotlights = new PlanItem("row of recessed spotlights", ItemShape.Spotlight, 200, 190, 240, 1, 4, 0,
            Wall, style: "BaffleSpot");
        var niche = new PlanItem("wall niche with shelves", ItemShape.Niche, 110, 0, 60, 12, 70, 0,
            Wall, (int)PlanWall.Back, 118, style: Styles.LinedNiche);

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [spotlights, niche], Now);
        var prompt = PlanPrompt.Write(plan, look: PhotoLook.Realistic);

        Assert.Contains("individual round opening", prompt, StringComparison.Ordinal);
        Assert.Contains("no track, plate, crossbar", prompt, StringComparison.Ordinal);
        Assert.Contains("There is no shelf or separate cabinet", prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("niche with shelves", prompt, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(2.6, 3.2, true)]
    [InlineData(4.0, 4.5, true)]
    [InlineData(6.0, 6.5, true)]
    [InlineData(2.4, 3.0)]
    [InlineData(3.0, 3.5)]
    [InlineData(4.0, 5.0)]
    [InlineData(6.0, 7.0)]
    [InlineData(3.0, 8.0)]
    [InlineData(8.0, 3.0)]
    public void Every_room_type_starts_with_a_door_windows_and_furniture_that_fit(double width, double length, bool automatic = false)
    {
        var catalog = new EmbeddedObjectCatalog();
        Assert.True(PhotoPalette.TryRead(automatic ? "#112233,#445566,#778899,#ABCDEF" : null, out var palette));

        Assert.All(Enum.GetValues<RoomType>(), type =>
        {
            var items = StarterLayout.For(type, width, length, 2.6, catalog.ForRoom(type), palette);
            var plan = NewPlan(width, length);
            if (automatic && type == RoomType.Kitchen)
            {
                Assert.Equal(width >= 4, items.Any(i => i.Label.Contains("island", StringComparison.OrdinalIgnoreCase)));
                Assert.Contains(items, i => i.Color == palette!.Fabric && i.Worktop?.Color == palette.Cabinet);
            }

            // A valid plan: every window and door fits on its wall.
            plan.Update("", width, length, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, items, Now);
            Assert.Single(items, i => i.Shape == ItemShape.Door);
            Assert.Contains(items, i => i.Shape == ItemShape.Window);
            // A ceiling light, over whatever stands below it (so it isn't counted as standing).
            Assert.Contains(items, i => i.Shape.IsCeilingLight());
            var standing = items.Where(i => i.Wall is null && !i.Shape.IsCeilingLight()).ToList();

            Assert.True(standing.Count >= (width * length >= 12 ? 4 : 2), $"{type} {width}×{length}: only {standing.Count} objects");

            // Everything is inside the walls, and nothing but rugs overlaps.
            var boxes = standing.Select(i =>
            {
                var (across, down) = i.Rotation % 180 == 0 ? (i.Width, i.Depth) : (i.Depth, i.Width);

                return (Item: i, X1: i.X - across / 2, Y1: i.Y - down / 2, X2: i.X + across / 2, Y2: i.Y + down / 2);
            }).ToList();

            Assert.All(boxes, b => Assert.True(b.X1 >= -1 && b.Y1 >= -1 && b.X2 <= width * 100 + 1 && b.Y2 <= length * 100 + 1, $"{type}: {b.Item.Label} is outside"));
            var solid = boxes.Where(b => b.Item.Shape != ItemShape.Rug).ToList();

            for (var i = 0; i < solid.Count; i++)
            {
                for (var j = i + 1; j < solid.Count; j++)
                {
                    var (a, b) = (solid[i], solid[j]);

                    Assert.False(a.X1 < b.X2 - 1 && b.X1 < a.X2 - 1 && a.Y1 < b.Y2 - 1 && b.Y1 < a.Y2 - 1, $"{type} {width}×{length}: {a.Item.Label} overlaps {b.Item.Label}");
                }
            }
        });
    }

    [Fact]
    public void Every_room_type_can_be_furnished_down_to_the_smallest_walls()
    {
        var catalog = new EmbeddedObjectCatalog();
        var sizes = new[] { 1.0, 1.2, 1.5, 1.8, 2.0, 2.4 };

        foreach (var type in Enum.GetValues<RoomType>())
        {
            foreach (var width in sizes)
            {
                foreach (var length in sizes.Append(6.0))
                {
                    var items = StarterLayout.For(type, width, length, 2.6, catalog.ForRoom(type));
                    var plan = NewPlan(width, length);

                    // Whatever fits is placed, inside the walls, and the plan takes it.
                    plan.Update("", width, length, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, items, Now);
                    Assert.All(items.Where(i => i.Wall is null), i =>
                    {
                        var (across, down) = i.Rotation % 180 == 0 ? (i.Width, i.Depth) : (i.Depth, i.Width);

                        Assert.True(i.X - across / 2 >= -1 && i.Y - down / 2 >= -1 && i.X + across / 2 <= width * 100 + 1 && i.Y + down / 2 <= length * 100 + 1,
                            $"{type} {width}×{length}: {i.Label} is outside");
                    });
                }
            }
        }
    }

    [Theory]
    [InlineData(RoomType.Hallway, 1.8, 4.5, "shoe cabinet", "entryway bench", "coat hook rail")]
    [InlineData(RoomType.Laundry, 2.4, 2.5, "washing machine", "tumble dryer", "utility base cabinet with a deep sink and tap")]
    [InlineData(RoomType.WalkInCloset, 3.0, 3.0, "built-in wardrobes", "open shelving with a hanging rail", "dressing table")]
    public void A_new_room_type_starts_with_its_main_furniture(RoomType type, double width, double length, string first, string second, string third)
    {
        var catalog = new EmbeddedObjectCatalog();
        var items = StarterLayout.For(type, width, length, 2.6, catalog.ForRoom(type));

        Assert.All(new[] { first, second, third }, label => Assert.Contains(items, i => i.Label == label));
    }

    [Fact]
    public void A_cooker_always_gets_its_hood_even_when_windows_fill_the_back_wall()
    {
        var type = RoomType.Kitchen;
        var catalog = new EmbeddedObjectCatalog();

        foreach (var (width, length) in new[] { (3.0, 3.5), (4.0, 5.0), (5.0, 6.0), (6.0, 7.0), (8.0, 4.0) })
        {
            var items = StarterLayout.For(type, width, length, 2.6, catalog.ForRoom(type));
            var cooker = items.SingleOrDefault(i => i.Label == "cooker");
            var hood = items.SingleOrDefault(i => i.Label == "cooker hood");

            Assert.True(cooker is not null, $"{type} {width}×{length}: no cooker");
            Assert.True(hood is not null, $"{type} {width}×{length}: no hood over the cooker");
            Assert.Equal(cooker.Rotation == 90 ? (int)PlanWall.Right : (int)PlanWall.Back, hood.Wall);
        }
    }

    [Fact]
    public void A_room_type_borrows_other_rooms_objects_and_is_named_in_words()
    {
        var catalog = new EmbeddedObjectCatalog();
        var laundry = catalog.ForRoom(RoomType.Laundry).Select(o => o.Key).ToList();
        var kitchenUnits = catalog.ForRoom(RoomType.Kitchen).Single(o => o.Key == "base-cabinets");
        var laundryUnits = catalog.ForRoom(RoomType.Laundry).Single(o => o.Key == "base-cabinets");

        // The laundry offers the kitchen's units, the bathroom's washing machine and the living room's plant, as they are.
        Assert.Contains("base-cabinets", laundry);
        Assert.Contains("washing-machine", laundry);
        Assert.Contains("plant", laundry);
        Assert.Equal((kitchenUnits.Label, kitchenUnits.Width, kitchenUnits.Worktop), (laundryUnits.Label, laundryUnits.Width, laundryUnits.Worktop));
        Assert.Equal("walk-in closet", PlanPrompt.RoomWords(RoomType.WalkInCloset));
        Assert.Equal("living room", PlanPrompt.RoomWords(RoomType.LivingRoom));
    }

    [Fact]
    public void A_room_starts_with_the_daylight_rules_glass_and_its_main_furniture()
    {
        var catalog = new EmbeddedObjectCatalog();

        var living = StarterLayout.For(RoomType.LivingRoom, 4, 5, 2.6, catalog.ForRoom(RoomType.LivingRoom));
        var glass = living.Where(i => i.Shape == ItemShape.Window).Sum(i => i.Width * i.Height);

        Assert.True(glass >= 4 * 5 * 10000 * 0.09, $"{glass} cm² of glass");
        Assert.All(living.Where(i => i.Shape == ItemShape.Window), w => Assert.Equal(((int)PlanWall.Back, 90.0), (w.Wall!.Value, w.Elevation)));
        Assert.Contains(living, i => i.Label == "three-seat sofa");
        Assert.Contains(living, i => i.Label == "coffee table");

        var bedroom = StarterLayout.For(RoomType.Bedroom, 4, 4, 2.6, catalog.ForRoom(RoomType.Bedroom));

        Assert.Contains(bedroom, i => i.Shape == ItemShape.Bed && i.Width == 160);
        Assert.Equal(2, bedroom.Count(i => i.Label == "nightstand"));
        var smallBedroom = StarterLayout.For(RoomType.Bedroom, 2.6, 2.4, 2.6, catalog.ForRoom(RoomType.Bedroom));

        Assert.Contains(smallBedroom, i => i.Shape == ItemShape.Bed && i.Width < 160);

        var dining = StarterLayout.For(RoomType.DiningRoom, 4, 5, 2.6, catalog.ForRoom(RoomType.DiningRoom));

        Assert.True(dining.Count(i => i.Label == "dining chair" || i.Shape == ItemShape.Chair) >= 4);
        var kitchen = StarterLayout.For(RoomType.Kitchen, 4, 4.5, 2.6, catalog.ForRoom(RoomType.Kitchen));

        Assert.Contains(kitchen, i => i.Label == "kitchen island" || i.Shape == ItemShape.Table);
        Assert.All(kitchen.Where(i => i.Shape == ItemShape.Window), w => Assert.Equal(110.0, w.Elevation));
    }

    [Fact]
    public async Task A_new_room_is_furnished_unless_the_user_wants_it_empty()
    {
        var create = new CreatePlan(_plans, new FixedUser("user-1"), new FixedClock(Now), new EmbeddedObjectCatalog(), new PlanDesigns(_designs, _plans, new FixedClock(Now)));

        var furnished = (await create.HandleAsync(new NewPlan("", RoomType.Bedroom, 4, 4, 2.6, Wall, Floor, FloorType.Wood, AiMode.Fake, true), CancellationToken.None)).Value;
        var empty = (await create.HandleAsync(new NewPlan("", RoomType.Bedroom, 4, 4, 2.6, Wall, Floor, FloorType.Wood, AiMode.Fake, false), CancellationToken.None)).Value;

        Assert.Contains(furnished.Items, i => i.Shape == ItemShape.Bed);
        Assert.Empty(empty.Items);
    }

    [Fact]
    public void An_object_with_only_a_corner_of_its_box_in_view_is_not_named()
    {
        var beside = new PlanItem("toilet", ItemShape.Rounded, 346, 318, 38, 65, 75, 90, Wall);
        var inside = new PlanItem("toilet", ItemShape.Rounded, 346, 60, 38, 65, 75, 90, Wall);

        var hidden = NewPlan(3.8, 3.4);
        var shown = NewPlan(3.8, 3.4);

        hidden.Update("", 3.8, 3.4, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [beside], Now);
        shown.Update("", 3.8, 3.4, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [inside], Now);

        Assert.DoesNotContain("toilet", PlanPrompt.Write(hidden), StringComparison.Ordinal);
        Assert.Contains("toilet", PlanPrompt.Write(shown), StringComparison.Ordinal);
    }

    [Fact]
    public void Bedroom_construction_is_stored_and_worded_for_the_photo_and_panorama()
    {
        var bed = new PlanItem("double bed", ItemShape.Bed, 175, 140, 160, 210, 100, 0, Floor, style: "ChannelBed");
        var wardrobe = new PlanItem("wardrobe", ItemShape.Box, 300, 60, 120, 60, 220, 0, Wall, style: "MirrorWardrobe");
        var dresser = new PlanItem("chest of drawers", ItemShape.Box, 70, 50, 95, 45, 80, 0, Floor, style: "SplitDrawers");
        IReadOnlyList<PlanItem> items = [bed, wardrobe, dresser];
        var json = (string)PlanItemsJson.Converter.ConvertToProvider(items)!;
        var back = (IReadOnlyList<PlanItem>)PlanItemsJson.Converter.ConvertFromProvider(json)!;
        var plan = NewPlan();

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, back, Now);

        var photo = PlanPrompt.Write(plan);
        var panorama = PanoramaPrompt.Write(plan);

        Assert.Equal(items, back);
        Assert.Contains("headboard with tall vertical upholstered channels", photo, StringComparison.Ordinal);
        Assert.Contains("full-height mirror panels", photo, StringComparison.Ordinal);
        Assert.Contains("two small drawers across the top", photo, StringComparison.Ordinal);
        Assert.Contains("headboard with tall vertical upholstered channels", panorama, StringComparison.Ordinal);
    }

    [Fact]
    public void Tabletop_shape_survives_storage_and_overrides_the_catalog_name()
    {
        var table = new PlanItem("round coffee table", ItemShape.Table, 100, 250, 120, 70, 40, 0, Floor, form: ItemForm.Hexagonal);
        IReadOnlyList<PlanItem> items = [table];
        var json = (string)PlanItemsJson.Converter.ConvertToProvider(items)!;
        var back = (IReadOnlyList<PlanItem>)PlanItemsJson.Converter.ConvertFromProvider(json)!;
        var prompt = PlanPrompt.Write(UpdatedWith(table));

        Assert.Equal(items, back);
        Assert.Contains("120 × 70 × 40 cm, with a hexagonal tabletop", prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("round coffee table", prompt, StringComparison.OrdinalIgnoreCase);
        Assert.Throws<DomainException>(() => new PlanItem("chair", ItemShape.Chair, 0, 0, 45, 50, 80, 0, Floor, form: ItemForm.Hexagonal));
        Assert.Throws<DomainException>(() => new PlanItem("table", ItemShape.Table, 0, 0, 90, 60, 75, 0, Floor, form: ItemForm.Circular));
        Assert.Throws<DomainException>(() => new PlanItem("table", ItemShape.Table, 0, 0, 90, 60, 75, 0, Floor, form: ItemForm.Square));
    }

    [Fact]
    public void Staircases_come_in_four_forms_and_only_a_staircase_has_them()
    {
        var wood = HexColor.Parse("#C9A27E");

        foreach (var form in new[] { ItemForm.Standard, ItemForm.LTurn, ItemForm.UTurn, ItemForm.Spiral })
        {
            var stairs = new PlanItem("staircase", ItemShape.Staircase, 200, 250, 160, 200, 280, 0, wood, form: form);
            IReadOnlyList<PlanItem> items = [stairs];
            var json = (string)PlanItemsJson.Converter.ConvertToProvider(items)!;

            Assert.Equal(items, (IReadOnlyList<PlanItem>)PlanItemsJson.Converter.ConvertFromProvider(json)!);
        }

        var colored = new PlanItem("staircase", ItemShape.Staircase, 200, 250, 90, 300, 280, 0, wood, stairs: new StairColors(HexColor.Parse("#112233"), HexColor.Parse("#445566")));
        IReadOnlyList<PlanItem> kept = [colored];
        var stored = (string)PlanItemsJson.Converter.ConvertToProvider(kept)!;

        Assert.Equal(kept, (IReadOnlyList<PlanItem>)PlanItemsJson.Converter.ConvertFromProvider(stored)!);
        Assert.Throws<DomainException>(() => new PlanItem("box", ItemShape.Box, 0, 0, 90, 60, 75, 0, wood, stairs: colored.Stairs));
        Assert.Throws<DomainException>(() => new PlanItem("sofa", ItemShape.Sofa, 100, 100, 200, 90, 85, 0, wood, form: ItemForm.Spiral));
        Assert.Throws<DomainException>(() => new PlanItem("staircase", ItemShape.Staircase, 200, 250, 160, 200, 280, 0, wood, form: ItemForm.Hexagonal));
    }

    [Fact]
    public void Corner_and_round_objects_suit_their_shape_are_stored_and_described()
    {
        var grey = HexColor.Parse("#8A8580");
        var corner = new PlanItem("L-shaped corner sofa", ItemShape.Sofa, 200, 100, 260, 160, 85, 0, grey, form: ItemForm.LShaped);
        var turned = new PlanItem("L-shaped corner sofa", ItemShape.Sofa, 200, 300, 260, 160, 85, 90, grey, form: ItemForm.LShaped);
        var rug = new PlanItem("round rug", ItemShape.Rug, 200, 250, 200, 200, 1, 0, HexColor.Parse("#D8C3A5"), form: ItemForm.Round);
        var table = new PlanItem("oval coffee table", ItemShape.Table, 100, 250, 120, 70, 40, 0, HexColor.Parse("#B8864B"), form: ItemForm.Round);

        // A chair can't be an L, a sofa can't be round, and a window is always a rectangle.
        Assert.Throws<DomainException>(() => new PlanItem("chair", ItemShape.Chair, 0, 0, 45, 50, 85, 0, grey, form: ItemForm.LShaped));
        Assert.Throws<DomainException>(() => new PlanItem("sofa", ItemShape.Sofa, 0, 0, 200, 90, 85, 0, grey, form: ItemForm.Round));
        Assert.Throws<DomainException>(() => new PlanItem("desk", ItemShape.Table, 0, 0, 160, 140, 75, 0, grey, form: ItemForm.PShaped));
        var bigSofa = new PlanItem("P-shaped corner sofa", ItemShape.Sofa, 200, 250, 300, 200, 85, 0, grey, form: ItemForm.PShaped);

        Assert.Throws<DomainException>(() => new PlanItem("window", ItemShape.Window, 100, 0, 120, 10, 140, 0, grey, (int)PlanWall.Back, 90, ItemForm.LShaped));
        // Only a window is arched, and only a box is a shower's glass.
        Assert.Equal(ItemForm.Arched, new PlanItem("arched window", ItemShape.Window, 100, 0, 100, 10, 170, 0, grey, (int)PlanWall.Back, 80, ItemForm.Arched).Form);
        Assert.Equal(ItemForm.GlassCubicle, new PlanItem("glass shower cubicle", ItemShape.Box, 50, 50, 90, 90, 200, 0, grey, form: ItemForm.GlassCubicle).Form);
        Assert.Throws<DomainException>(() => new PlanItem("door", ItemShape.Door, 100, 0, 90, 5, 210, 0, grey, (int)PlanWall.Back, 0, ItemForm.Arched));
        Assert.Throws<DomainException>(() => new PlanItem("bed", ItemShape.Bed, 100, 100, 160, 200, 50, 0, grey, form: ItemForm.GlassScreen));
        // A swivel office chair is a chair.
        Assert.Equal(ItemForm.Swivel, new PlanItem("office chair", ItemShape.Chair, 100, 100, 52, 61, 115, 0, grey, form: ItemForm.Swivel).Form);
        Assert.Throws<DomainException>(() => new PlanItem("sofa", ItemShape.Sofa, 100, 100, 200, 90, 85, 0, grey, form: ItemForm.Swivel));

        IReadOnlyList<PlanItem> items = [corner, rug, Sofa()];
        var json = (string)PlanItemsJson.Converter.ConvertToProvider(items)!;

        Assert.Equal(items, (IReadOnlyList<PlanItem>)PlanItemsJson.Converter.ConvertFromProvider(json)!);
        Assert.Equal(2, json.Split("\"form\"").Length - 1);

        var plan = NewPlan();

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [corner, turned, rug, table, bigSofa], Now);
        var text = PlanPrompt.Write(plan);

        // The leg is at the right end before turning: 80 cm parts, its middle 90 cm right of and 40 cm in front of the middle.
        Assert.Contains("260 × 160 × 85 cm, L-shaped (its back run, across its whole width, is 80 cm deep; its corner leg is 80 cm wide, its middle 290 cm from the left wall and 140 cm from the far wall), facing the camera", text, StringComparison.Ordinal);
        Assert.Contains("its corner leg is 80 cm wide, its middle 160 cm from the left wall and 390 cm from the far wall", text, StringComparison.Ordinal);
        Assert.Contains("200 × 200 cm, flat on the floor, round seen from above", text, StringComparison.Ordinal);
        Assert.Contains("120 × 70 × 40 cm, oval seen from above", text, StringComparison.Ordinal);
        Assert.Contains("300 × 200 × 85 cm, P-shaped (its back run, across its whole width, is 80 cm deep; its corner leg is 80 cm wide, its middle 310 cm from the left wall and 250 cm from the far wall; at its front end the leg widens into a chaise 136 × 80 cm, its middle 282 cm from the left wall and 310 cm from the far wall)", text, StringComparison.Ordinal);

        // Each part resizes on its own, inside the object; the usual parts come with a new corner object and are stored.
        Assert.Equal(new ItemParts(80, 80, 136, 80), bigSofa.Parts);
        var resized = new PlanItem("P-shaped corner sofa", ItemShape.Sofa, 200, 250, 300, 200, 85, 0, grey, form: ItemForm.PShaped, parts: new ItemParts(95, 70, 160, 90));

        Assert.Contains("its back run, across its whole width, is 95 cm deep; its corner leg is 70 cm wide",
            PlanPrompt.Write(UpdatedWith(resized)), StringComparison.Ordinal);
        Assert.Throws<DomainException>(() => new PlanItem("sofa", ItemShape.Sofa, 0, 0, 300, 200, 85, 0, grey, form: ItemForm.PShaped, parts: new ItemParts(150, 70, 160, 90)));
        Assert.Throws<DomainException>(() => new PlanItem("sofa", ItemShape.Sofa, 0, 0, 300, 200, 85, 0, grey, form: ItemForm.PShaped, parts: new ItemParts(95, 170, 160, 90)));
        Assert.Throws<DomainException>(() => new PlanItem("sofa", ItemShape.Sofa, 0, 0, 220, 95, 85, 0, grey, parts: new ItemParts(50, 50)));
        var mirrored = new PlanItem("L-shaped corner sofa", ItemShape.Sofa, 200, 100, 260, 160, 85, 0, grey, form: ItemForm.LShaped, parts: new ItemParts(80, 80, LegLeft: true));

        // Mirrored, the leg is at the back run's left end: its middle 90 cm left of the sofa's.
        Assert.Contains("its corner leg is 80 cm wide, its middle 110 cm from the left wall and 140 cm from the far wall", PlanPrompt.Write(UpdatedWith(mirrored)),
            StringComparison.Ordinal);
        var stored = (string)PlanItemsJson.Converter.ConvertToProvider(new List<PlanItem> { resized, mirrored })!;

        Assert.Equal([resized, mirrored], (IReadOnlyList<PlanItem>)PlanItemsJson.Converter.ConvertFromProvider(stored)!);
    }

    /// <summary>A new living room holding one object.</summary>
    /// <param name="item">The object.</param>
    private static RoomPlan UpdatedWith(PlanItem item)
    {
        var plan = NewPlan();

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [item], Now);

        return plan;
    }

    [Fact]
    public void The_prompt_carries_the_style_and_the_users_own_words()
    {
        var plan = NewPlan();

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [Sofa()], Now);

        var text = PlanPrompt.Write(plan, PhotoStyle.Boho, " evening light, candles on the table ");

        // The style names no colors, so it can't recolor the objects. It and the user's own words come right after the
        // opening (at the end they were ignored), and the objects' colors are confirmed last.
        Assert.Contains("the color it has in the render. Style every object as boho: rattan and cane panels, woven textures, macramé and fringes, turned wood. Give each object the handles, legs, fronts, trims and textures of this style, so the style is clearly visible, while it keeps its place, outline and size. Each object's own color comes first: where the style's usual materials or finishes would change it, the object keeps its color and takes only the style's shapes and details. Appliances are not styled. Whatever the style, the sofa stays warm grey. The photo must also show: evening light, candles on the table. Every wall in view is one continuous surface", text, StringComparison.Ordinal);
        // An appliance is marked so the style leaves it plain; other objects are not.
        var fridge = new PlanItem("American fridge freezer", ItemShape.Box, 300, 40, 90, 70, 180, 0, HexColor.Parse("#C8C8C8"));

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [Sofa(), fridge], Now);
        var withFridge = PlanPrompt.Write(plan, PhotoStyle.Boho);

        Assert.Contains("90 × 70 × 180 cm, a plain modern appliance in this color, not styled, facing the camera", withFridge, StringComparison.Ordinal);
        Assert.Single(withFridge.Split("not styled,").Skip(1));
        // With a style, the room's own appliances and colors are named right after it.
        Assert.Contains("Whatever the style, the American fridge freezer stays a plain, modern appliance. Whatever the style, the sofa stays warm grey.", withFridge, StringComparison.Ordinal);
        Assert.DoesNotContain("Whatever the style", PlanPrompt.Write(plan), StringComparison.Ordinal);
        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [Sofa()], Now);
        Assert.EndsWith("Every object keeps exactly the color listed for it and shown in the render.", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Style every object", PlanPrompt.Write(plan), StringComparison.Ordinal);

        // Without decorations the photo holds only what the render does; with them, only those are added, each named on
        // its object (a window's curtains too). Decorations are trimmed, distinct, short and few, and they are stored.
        Assert.Contains("Everything in the photo is already in the render: keep the rest of the room empty", text, StringComparison.Ordinal);
        Assert.DoesNotContain("decorat", text, StringComparison.Ordinal);
        var dressed = new PlanItem("sofa", ItemShape.Sofa, 200, 80, 220, 95, 85, 0, HexColor.Parse("#8A8580"), decorations: new ItemDecorations([" cushions ", "throw blanket", "open book"]));
        var curtained = new PlanItem("window", ItemShape.Window, 100, 0, 120, 10, 140, 0, HexColor.Parse("#F4F1EA"), (int)PlanWall.Back, 90, decorations: new ItemDecorations(["sheer curtains"]));

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [dressed, curtained], Now);
        var decorated = PlanPrompt.Write(plan);

        Assert.Contains("apart from the decorations named with their objects below, each resting on or hanging at the one object it is named with and on no other object", decorated, StringComparison.Ordinal);
        Assert.Contains("facing the camera, decorated with cushions, throw blanket and open book.", decorated, StringComparison.Ordinal);
        Assert.Contains("its bottom 90 cm above the floor, decorated with sheer curtains.", decorated, StringComparison.Ordinal);
        // Decorations on an object the camera can't see are left out, and so is the sentence about them.
        var behind = new PlanItem("sofa", ItemShape.Sofa, 200, 470, 220, 50, 85, 0, HexColor.Parse("#8A8580"), decorations: new ItemDecorations(["cushions"]));

        plan.Update("", 4, 5, 2.6, Wall, Floor, FloorType.Wood, PlanWall.Back, [behind, Sofa()], Now);
        Assert.DoesNotContain("decorat", PlanPrompt.Write(plan), StringComparison.Ordinal);
        Assert.Throws<DomainException>(() => new ItemDecorations(["cushions", "Cushions"]));
        Assert.Throws<DomainException>(() => new ItemDecorations(["  "]));
        Assert.Throws<DomainException>(() => new ItemDecorations([new string('x', 61)]));
        Assert.Throws<DomainException>(() => new ItemDecorations(Enumerable.Range(1, 9).Select(n => $"thing {n}")));
        IReadOnlyList<PlanItem> both = [dressed, curtained, Sofa()];
        var storedJson = (string)PlanItemsJson.Converter.ConvertToProvider(both)!;

        Assert.Equal(both, (IReadOnlyList<PlanItem>)PlanItemsJson.Converter.ConvertFromProvider(storedJson)!);
        Assert.Equal(2, storedJson.Split("\"decorations\"").Length - 1);
    }

    /// <summary>The fake AI with the room builder's fakes.</summary>
    /// <param name="images">The image model, if not the fake one.</param>
    private static FixedAiProviders Ai(IImageGenerator? images = null)
    {
        return new FixedAiProviders(new FakeRoomBuilderAi(NoDelay), images ?? new FakeImageGenerator(NoDelay));
    }

    /// <summary>The generate use case with the fake AI and a real photo processor.</summary>
    /// <param name="user">The current user.</param>
    /// <param name="images">The image model, if not the fake one.</param>
    /// <param name="products">The shared products, if the test uses uploaded images.</param>
    private GeneratePlanRoom Generator(string user = "user-1", IImageGenerator? images = null, IProductRepository? products = null, IKitchenPhotoAlignment? alignment = null)
    {
        var clock = new FixedClock(Now);
        var takes = new TakeStore(new SkiaPhotoProcessor(), _storage, clock);

        return new GeneratePlanRoom(new EmbeddedObjectCatalog(), _plans, _rooms, new FixedUser(user), Ai(images), takes,
            new PlanPhotos(_rooms, new FixedUser(user), new PlanDesigns(_designs, _plans, clock), new RoomRemover(_rooms, _storage, NullLogger<RoomRemover>.Instance), NullLogger<PlanPhotos>.Instance), new SkiaPhotoColors(NullLogger<SkiaPhotoColors>.Instance), clock, new SkiaProductReferenceSheet(), new UploadedPhotoReferences(products ?? new FakeProducts(), _storage, new SkiaProductReferenceSheet()), alignment);
    }
}
