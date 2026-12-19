using DesignApp.Application.Interfaces;
using DesignApp.Infrastructure.Builder;
using DesignApp.Application.Helpers;
using DesignApp.Application.Objects;
using DesignApp.Application.UseCases;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Objects;
using DesignApp.Infrastructure.Ai;
using DesignApp.Infrastructure.Ai.Fakes;
using DesignApp.Infrastructure.Photos;
using DesignApp.Tests;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SkiaSharp;

using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Builder;

/// <summary>
/// A room's 360-degree photo: its prompt, making it as a new room (whose photo is the view straight ahead), saving more
/// views of it, and how views are cut out of it.
/// </summary>
public class PanoramaTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 24, 9, 0, 0, TimeSpan.Zero);
    private static readonly IOptions<AiOptions> NoDelay = Options.Create(new AiOptions { UseFakes = true });
    private static readonly HexColor Grey = HexColor.Parse("#8A8580");

    private readonly FakePlans _plans = new();
    private readonly FakeRooms _rooms = new();
    private readonly FakeDesigns _designs = new();
    private readonly FakeStorage _storage = new();
    private readonly FixedClock _clock = new(Now);
    private readonly RecordingImageGenerator _images = new();
    private readonly SkiaPanoramaImaging _imaging = new();
    private readonly RecordingPhotoColors _colors = new();
    private readonly byte[] _guide = TestImages.Create(512, 256, SKEncodedImageFormat.Png);

    [Fact]
    public void The_prompt_keeps_the_projection_and_names_every_object_with_its_color_and_width()
    {
        var plan = Plan();

        var prompt = PanoramaPrompt.Write(plan);

        Assert.Contains("360-degree equirectangular panoramic photograph", prompt, StringComparison.Ordinal);
        Assert.Contains("1. warm grey (#8A8580) sofa, 220 cm wide, decorated with cushions", prompt, StringComparison.Ordinal);
        Assert.Contains("400 cm by 500 cm", prompt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task With_the_views_masks_the_photos_colors_are_brought_back_to_the_plan_as_for_the_angle_photos()
    {
        var plan = Plan();
        var masks = TestImages.Create(512, 256, SKEncodedImageFormat.Png);
        var spot = new OutlinePoint(200, 300);

        var withMasks = await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, spot, MasksPng: masks), new PanoramaRun(null), CancellationToken.None);
        var call = Assert.Single(_colors.Calls);
        var without = await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, spot), new PanoramaRun(null), CancellationToken.None);
        var tooLarge = await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, spot, MasksPng: new byte[DesignApp.Application.Constants.Builder.MaxMasksBytes + 1]), new PanoramaRun(null), CancellationToken.None);

        Assert.True(withMasks!.Succeeded, withMasks.Error);
        Assert.Equal((_guide, masks), call);
        Assert.True(without!.Succeeded, without.Error);
        Assert.Single(_colors.Calls); // none without masks
        Assert.Equal(DesignApp.Application.Constants.Messages.PhotoMasks, tooLarge!.Error);
    }

    private sealed class HostedRenderer(byte[] picture) : IRoomPanoramaRenderer
    {
        public Task<Result<byte[]>> RenderAsync(byte[] scene, CancellationToken cancellationToken)
        {
            return Task.FromResult(Result.Success(picture));
        }
    }

    [Theory]
    [InlineData(true, true, 2, 0, "front + reverse")]
    [InlineData(true, false, 1, 0, "front")]
    [InlineData(false, true, 1, 0, "reverse")]
    [InlineData(false, false, 0, 0, "")]
    [InlineData(true, true, 2, 1, "reverse")]
    [InlineData(true, true, 2, 2, "front")]
    public async Task Hosted_panorama_requests_one_edit_per_visible_direction(bool front, bool back, int calls, int reject, string accepted)
    {
        var plan = Plan();
        plan.Update("", 4, 5, 2.6, plan.WallColor, plan.FloorColor, FloorType.Wood, PlanWall.Back, [], Now);
        Assert.True(PhotoPalette.TryRead("#112233,#445566,#778899,#ABCDEF", out var palette));
        var mask = TestImages.Create(1024, 1024, SKEncodedImageFormat.Png);
        var request = new PanoramaRequest(_guide, PhotoStyle.Modern, new OutlinePoint(200, 300), front ? mask : null, StartYaw: 110)
        {
            Scene = [1],
            ReverseMask = back ? mask : null,
        };
        var run = new PanoramaRun(null, PhotoLook.Automatic, Ai: AiMode.Real, Palette: palette);
        var attempt = 0;
        var images = new RecordingImageGenerator(bytes => ++attempt == reject ? [1] : bytes);
        var made = await Generator(image: images, renderer: new HostedRenderer(_guide)).HandleAsync(plan.Id, request, run, CancellationToken.None);

        Assert.True(made!.Succeeded, made.Error);
        Assert.Equal(4096, made.Value.Panorama!.Width);
        Assert.EndsWith(accepted.Length == 0 ? "4K" : $"4K + AI ({accepted})", Assert.Single(_rooms.Takes).Note);
        Assert.Equal(calls, images.Calls.Count);
        Assert.All(images.Sizes, size => Assert.Equal(new PhotoSize(1024, 1024), size));
    }

    [Fact]
    public void Mask_keeps_the_room_and_changed_silhouettes_out_of_the_edit()
    {
        const int edge = 32;
        var ids = Enumerable.Repeat((byte)1, edge * edge * 4).ToArray();
        byte[] dark = [20, 25, 30];

        Assert.Equal(1, FurnitureMask.Weight(ids, edge, 16, 16, dark, dark));
        Assert.Equal(0, FurnitureMask.Weight(ids, edge, 16, 16, dark, [220, 230, 240]));
        ids[4 * (16 * edge + 17)] = 2;
        Assert.Equal(0, FurnitureMask.Weight(ids, edge, 16, 16, dark, dark));
        ids[4 * (16 * edge + 16)] = 0;
        Assert.Equal(0, FurnitureMask.Weight(ids, edge, 16, 16, dark, dark));
    }

    [Fact]
    public async Task Automatic_panorama_makes_an_ordinary_photo_per_face_and_joins_them()
    {
        var plan = Plan();
        var faces = Enumerable.Range(0, 4).Select(_ => TestImages.Create(1024, 1536, SKEncodedImageFormat.Png)).ToList();
        var spot = new OutlinePoint(200, 300);

        plan.Update("", 4, 5, 2.6, plan.WallColor, plan.FloorColor, FloorType.Wood, PlanWall.Back, [], Now);
        Assert.True(PhotoPalette.TryRead("#112233,#445566,#778899,#ABCDEF", out var palette));
        var automatic = new PanoramaRun(null, PhotoLook.Automatic, Palette: palette);
        var made = await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.Modern, spot, FacePngs: faces), automatic, CancellationToken.None);
        var prompts = string.Join(" | ", _images.Calls.Select(call => call.Prompt));
        var missing = await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.Modern, spot), automatic, CancellationToken.None);
        var wrongSize = await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.Modern, spot, FacePngs: [.. faces[..3], _guide]), automatic, CancellationToken.None);

        Assert.True(made!.Succeeded, made.Error);
        Assert.Equal(4, _images.Calls.Count);
        Assert.All(_images.Calls, call => Assert.Null(call.Boxes));
        Assert.All(_images.Sizes, size => Assert.Equal(new PhotoSize(1024, 1536), size));
        // Without a run's photo, the view straight ahead is made first, and the other three copy only its look.
        Assert.Same(faces[3], _images.Calls[0].Image);
        Assert.Null(_images.References[0]);
        Assert.All(_images.References.Skip(1), reference => Assert.Same(faces[3], reference));
        Assert.DoesNotContain("Image 2", _images.Calls[0].Prompt, StringComparison.Ordinal);
        Assert.All(_images.Calls.Skip(1), call => Assert.Contains("Take only the look", call.Prompt, StringComparison.Ordinal));
        Assert.Contains("add no furniture", prompts, StringComparison.Ordinal);
        Assert.All(_images.Calls, call => Assert.Contains("This view shows", call.Prompt, StringComparison.Ordinal));
        Assert.DoesNotContain("Design and furnish", prompts, StringComparison.Ordinal);
        Assert.Contains("modern", prompts, StringComparison.Ordinal);
        Assert.Contains("Dominant #112233 (60%)", prompts, StringComparison.Ordinal);
        Assert.DoesNotContain("equirectangular", prompts, StringComparison.Ordinal);
        Assert.Equal((4096, 2048), (made.Value.Panorama!.Width, made.Value.Panorama.Height));
        Assert.Empty(_colors.Calls);
        Assert.Equal("360° view, straight ahead", Assert.Single(_rooms.Takes).Note);
        Assert.Equal(DesignApp.Application.Constants.Messages.PanoramaFaces, missing!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.PanoramaFaces, wrongSize!.Error);
        Assert.Equal(4, _images.Calls.Count);
    }

    /// <summary>A brightness step at the wrap must disappear without repainting the centre.</summary>
    [Fact]
    public void Closure_matches_the_wrap_and_poles_and_keeps_the_centre()
    {
        using var sphere = new SKBitmap(640, 320);
        sphere.Erase(SKColors.Black);
        sphere.Erase(SKColors.White, new SKRectI(320, 0, 640, 320));
        sphere.SetPixel(320, 160, SKColors.Blue);

        SphereClosure.Apply(sphere);

        Assert.Equal(SKColors.Blue, sphere.GetPixel(320, 160));
        Assert.Equal(sphere.GetPixel(0, 160), sphere.GetPixel(639, 160));
        Assert.Equal(sphere.GetPixel(150, 0), sphere.GetPixel(450, 0));
        Assert.Equal(sphere.GetPixel(150, 319), sphere.GetPixel(450, 319));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Flare_uses_one_sphere_and_optional_appearance_reference(bool withReference)
    {
        var plan = Plan();
        Assert.True(PhotoPalette.TryRead("#112233,#445566,#778899,#ABCDEF", out var palette));
        var still = withReference
            ? (await RoomPhotos().HandleAsync(plan.Id, new PlanPhotoRequest(TestImages.Create(1280, 960), PhotoStyle.Modern),
                new PhotoRun(null, "front"), CancellationToken.None))!.Value
            : null;
        var recorder = new RecordingImageGenerator(_ => TestImages.Create(3840, 1920));
        var request = new PanoramaRequest(_guide, PhotoStyle.Modern, new OutlinePoint(200, 300));
        var run = new PanoramaRun(null, PhotoLook.Automatic, still?.Id, Ai: AiMode.Real, Palette: palette);

        var made = await Generator(image: recorder, gpt: true).HandleAsync(plan.Id, request, run, CancellationToken.None);

        Assert.True(made!.Succeeded, made.Error);
        var call = Assert.Single(recorder.Calls);
        Assert.Null(call.Boxes);
        Assert.Equal(withReference, Assert.Single(recorder.References) is not null);
        Assert.Equal(withReference, call.Prompt.Contains("Image 2", StringComparison.Ordinal));
        Assert.Contains("equirectangular", call.Prompt);
        Assert.Equal(new PanoramaSettings(true).NativeSize(), Assert.Single(recorder.Sizes));
        Assert.Equal(4096, made.Value.Panorama!.Width);
        Assert.Equal(2048, made.Value.Panorama.Height);
    }

    [Fact]
    public async Task Malformed_Flare_output_never_triggers_a_second_paid_call()
    {
        var plan = Plan();
        Assert.True(PhotoPalette.TryRead("#112233,#445566,#778899,#ABCDEF", out var palette));
        var run = new PanoramaRun(null, PhotoLook.Automatic, Ai: AiMode.Real, Palette: palette);
        var request = new PanoramaRequest(_guide, PhotoStyle.Modern, new OutlinePoint(200, 300));

        var result = await Generator(gpt: true).HandleAsync(plan.Id, request, run, CancellationToken.None);

        Assert.Equal(DesignApp.Application.Constants.Messages.PanoramaPicture, result!.Error);
        Assert.Single(_images.Calls);
        Assert.Empty(_rooms.Takes);
    }

    [Fact]
    public async Task Real_automatic_panorama_uses_one_measured_sphere_without_persisting_the_layout()
    {
        var kitchen = RoomPlan.Create(Guid.CreateVersion7(Now), "user-1", "", RoomType.Kitchen, 4, 4.5, 2.7,
            HexColor.Parse("#F4F1EA"), HexColor.Parse("#E8E2D6"), FloorType.Tiles, AiMode.Real, Now);
        _plans.Add(kitchen);
        Assert.True(PhotoPalette.TryRead("#B3BDA7,#C39F76,#597665,#51463C", out var palette));
        var guide = TestImages.Create(4096, 2048, SKEncodedImageFormat.Png);
        var request = new PanoramaRequest(guide, PhotoStyle.Modern, new OutlinePoint(200, 320), guide,
            Boxes: [new ItemBox(1, 0.1, 0.1, 0.2, 0.2)]);
        var run = new PanoramaRun(null, PhotoLook.Automatic, Palette: palette);

        var made = await Generator().HandleAsync(kitchen.Id, request, run, CancellationToken.None);

        Assert.True(made!.Succeeded, made.Error);
        var call = Assert.Single(_images.Calls);
        var box = Assert.Single(call.Boxes!);

        Assert.Contains("equirectangular", call.Prompt);
        Assert.Contains("clear work surface", call.Prompt);
        Assert.Contains("#B3BDA7", call.Prompt);
        Assert.Contains("without added decor", box.Description);
        Assert.DoesNotContain("fruit bowl", call.Prompt);
        Assert.Equal(new PhotoSize(4096, 2048) { AutomaticPanorama = new(false) }, Assert.Single(_images.Sizes));
        Assert.DoesNotContain("Styled 3D", Assert.Single(_rooms.Takes).Note);
        Assert.Empty(kitchen.Items);
        Assert.NotNull(made.Value.Panorama);

        var bad = request with { Boxes = [new ItemBox(999, 0.1, 0.1, 0.2, 0.2)] };
        var rejected = await Generator().HandleAsync(kitchen.Id, bad, run, CancellationToken.None);

        Assert.Equal(DesignApp.Application.Constants.Messages.PhotoBoxes, rejected!.Error);
        Assert.Single(_images.Calls);
    }

    [Fact]
    public async Task Automatic_panorama_keeps_the_3d_room_if_the_first_generated_camera_moves()
    {
        var plan = Plan();
        Assert.True(PhotoPalette.TryRead("#112233,#445566,#778899,#ABCDEF", out var palette));
        var face = Frame(0, SKColors.Black);
        var distorted = Frame(38, SKColors.Black);
        var recorder = new RecordingImageGenerator(_ => distorted);
        var request = new PanoramaRequest(_guide, PhotoStyle.Modern, new OutlinePoint(200, 300),
            FacePngs: [face, face, face, face]);
        var run = new PanoramaRun(null, PhotoLook.Automatic, Palette: palette);

        var made = await Generator(image: recorder).HandleAsync(plan.Id, request, run, CancellationToken.None);

        Assert.True(made!.Succeeded, made.Error);
        Assert.Single(recorder.Calls);
        Assert.Equal(DesignApp.Application.Constants.Panoramas.GuideNote, Assert.Single(_rooms.Takes).Note);
    }

    [Fact]
    public void Geometry_check_accepts_a_new_finish_but_rejects_a_shifted_view()
    {
        var guide = Frame(0, SKColors.Black);

        Assert.True(_imaging.MatchesProjection(Frame(0, SKColors.DarkSlateGray), guide));
        Assert.False(_imaging.MatchesProjection(Frame(38, SKColors.DarkSlateGray), guide));
    }

    [Fact]
    public void Stitch_uses_the_3d_guide_for_the_ceiling_and_floor()
    {
        var guide = TestImages.Create(64, 32, SKEncodedImageFormat.Png);
        var face = Frame(0, SKColors.Black);
        var joined = _imaging.Stitch([new PanoramaFace(face, new PanoramaView(0, 0, 90))], 64, 32, guide);

        Assert.True(joined.Succeeded, joined.Error);
        using var stored = SKBitmap.Decode(joined.Value);
        using var source = SKBitmap.Decode(guide);
        foreach (var y in new[] { 0, 31 })
        {
            // Stay clear of the red/blue boundary where JPEG subsamples chroma.
            var pole = stored.GetPixel(48, y);
            var expected = source.GetPixel(48, y);
            Assert.InRange(Math.Abs(pole.Red - expected.Red), 0, 8);
            Assert.InRange(Math.Abs(pole.Green - expected.Green), 0, 8);
            Assert.InRange(Math.Abs(pole.Blue - expected.Blue), 0, 8);
        }
    }

    private static byte[] Frame(int offset, SKColor finish)
    {
        using var bitmap = new SKBitmap(1024, 1536);
        using var canvas = new SKCanvas(bitmap);
        using var paint = new SKPaint { Color = finish };
        canvas.Clear(SKColors.White);
        canvas.DrawRect(190 + offset, 90, 180, 1180, paint);
        canvas.DrawRect(580 + offset, 430, 250, 890, paint);
        canvas.DrawRect(450 + offset, 100, 40, 1200, paint);
        using var image = SKImage.FromBitmap(bitmap);
        using var png = image.Encode(SKEncodedImageFormat.Png, 100);

        return png.ToArray();
    }

    [Fact]
    public void Photos_cut_along_the_faces_join_back_into_the_same_panorama()
    {
        const int width = 512;
        const int height = 256;
        var (ceiling, floor) = (new SKColor(200, 210, 220), new SKColor(120, 90, 60));
        using var source = new SKBitmap(width, height);

        // Each direction around has its own color, so a photo joined in the wrong place or turned the wrong way shows.
        // The plain ceiling and floor, which the level photos don't reach in the middle, are filled in from their edges.
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var lat = Math.PI / 2 - (y + 0.5) / height * Math.PI;
                var lon = (x + 0.5) / width * 2 * Math.PI - Math.PI;
                var around = new SKColor(Shade(Math.Sin(lon)), Shade(Math.Sin(lat) * 2), Shade(Math.Cos(lon)));

                source.SetPixel(x, y, Math.Abs(lat) < Math.PI / 6 ? around : lat > 0 ? ceiling : floor);
            }
        }

        using var encoded = source.Encode(SKEncodedImageFormat.Png, 100);
        var panorama = encoded.ToArray();
        var faces = DesignApp.Application.Constants.Panoramas.Faces.Select(view => new PanoramaFace(_imaging.Cut(panorama, view, 256, 384), view)).ToList();

        var stitched = _imaging.Stitch(faces, width, height);
        using var joined = SKBitmap.Decode(stitched.Value);
        var error = 0.0;

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var (want, got) = (source.GetPixel(x, y), joined.GetPixel(x, y));

                error += Math.Abs(want.Red - got.Red) + Math.Abs(want.Green - got.Green) + Math.Abs(want.Blue - got.Blue);
            }
        }

        error /= width * height * 3.0;

        Assert.True(stitched.Succeeded, stitched.Error);
        Assert.Equal((width, height), (joined.Width, joined.Height));
        Assert.True(error < 6, $"The joined panorama is off by {error:0.0} per channel on average.");
    }

    [Fact]
    public void A_photo_that_is_not_an_image_cannot_be_joined()
    {
        var faces = DesignApp.Application.Constants.Panoramas.Faces.Select(view => new PanoramaFace([1, 2, 3], view)).ToList();

        var stitched = _imaging.Stitch(faces, 64, 32);

        Assert.False(stitched.Succeeded);
        Assert.Equal(DesignApp.Application.Constants.Messages.PanoramaPicture, stitched.Error);
    }

    /// <summary>A part of a direction (-1 to 1) as a color channel.</summary>
    /// <param name="part">The part.</param>
    private static byte Shade(double part)
    {
        return (byte)Math.Round((part + 1) * 127.5);
    }

    [Fact]
    public async Task The_direct_panorama_saves_the_capture_and_initial_view_without_ai()
    {
        var plan = Plan();
        var spot = new OutlinePoint(200, 300);

        var made = await Generator().HandleAsync(plan.Id,
            new PanoramaRequest(_guide, PhotoStyle.AsBuilt, spot, MasksPng: _guide),
            new PanoramaRun(null, PhotoLook.Render, Ai: AiMode.Real), CancellationToken.None);

        Assert.True(made!.Succeeded, made.Error);
        var panorama = made.Value.Panorama!;

        Assert.Equal(spot, panorama.Spot);
        Assert.True(_storage.Files.ContainsKey(panorama.Key));
        Assert.Single(_rooms.Takes);
        Assert.Empty(_images.Calls);
        Assert.Empty(_colors.Calls);
    }

    [Fact]
    public async Task A_panorama_makes_a_room_whose_photo_is_the_view_straight_ahead()
    {
        var plan = Plan();

        var made = await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, new OutlinePoint(200, 300), Boxes: [new ItemBox(0, 0.4, 0.5, 0.6, 0.7)]), new PanoramaRun(null), CancellationToken.None);
        var room = made!.Value;
        var take = Assert.Single(_rooms.Takes);

        // The image model makes a 4K photo; it is stored whole, and the room's photo is cut from it.
        Assert.Equal(new PhotoSize(4096, 2048), Assert.Single(_images.Sizes));
        Assert.Equal((4096, 2048, new OutlinePoint(200, 300)), (room.Panorama!.Width, room.Panorama.Height, room.Panorama.Spot));
        Assert.True(_storage.Files.ContainsKey(room.Panorama.Key));
        Assert.Equal((1024, 768, "360° view, straight ahead"), (take.Width, take.Height, take.Note));
        Assert.Equal(take.Id, room.ChosenTakeId);
        Assert.Contains("360-degree", _images.Calls[0].Prompt, StringComparison.Ordinal);
        Assert.Equal("object1", Assert.Single(_images.Calls[0].Boxes!).Label);
        // A signed-in user's room goes into the plan's design, as a Generate run's does.
        Assert.Contains(Assert.Single(_designs.All).Rooms, r => r.RoomId == room.Id);
    }

    [Fact]
    public async Task A_bad_view_spot_or_box_is_refused_before_any_photo_is_made()
    {
        var plan = Plan();
        var generate = Generator();
        var spot = new OutlinePoint(200, 300);
        var square = TestImages.Create(256, 256, SKEncodedImageFormat.Png);
        var jpeg = TestImages.Create(512, 256);

        Assert.Equal(DesignApp.Application.Constants.Messages.PanoramaGuide,
            (await generate.HandleAsync(plan.Id, new PanoramaRequest(square, PhotoStyle.AsBuilt, spot), new PanoramaRun(null), CancellationToken.None))!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.PanoramaGuide,
            (await generate.HandleAsync(plan.Id, new PanoramaRequest(jpeg, PhotoStyle.AsBuilt, spot), new PanoramaRun(null), CancellationToken.None))!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.PanoramaSpot,
            (await generate.HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, new OutlinePoint(-20, 300)), new PanoramaRun(null), CancellationToken.None))!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.PhotoBoxes,
            (await generate.HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, spot, Boxes: [new ItemBox(5, 0.1, 0.1, 0.2, 0.2)]), new PanoramaRun(null), CancellationToken.None))!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.ReplacedRoomMissing,
            (await generate.HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, spot), new PanoramaRun(Guid.NewGuid()), CancellationToken.None))!.Error);
        Assert.Empty(_images.Calls);
        Assert.Null(await Generator("someone-else").HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, spot), new PanoramaRun(null), CancellationToken.None));
    }

    [Fact]
    public async Task A_saved_view_is_cut_from_the_panorama_and_a_room_without_one_is_refused()
    {
        var plan = Plan();
        var room = (await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, new OutlinePoint(200, 300)), new PanoramaRun(null), CancellationToken.None))!.Value;
        var save = new SaveRoomPanoramaView(_rooms, new FixedUser("user-1"), _storage, _imaging, Takes());

        var saved = await save.HandleAsync(room.Id, new PanoramaView(40, -5, 60), CancellationToken.None);

        // No AI: the view comes from the stored photo.
        Assert.Equal("360° view, 40° right", saved!.Value.Note);
        Assert.Equal(2, _rooms.Takes.Count);
        Assert.Single(_images.Calls);
        Assert.Equal(DesignApp.Application.Constants.Messages.PanoramaView,
            (await save.HandleAsync(room.Id, new PanoramaView(40, 0, 120), CancellationToken.None))!.Error);
        // The rear wall spans both ends of the equirectangular image.
        Assert.True((await save.HandleAsync(room.Id, new PanoramaView(-170, 0, 60), CancellationToken.None))!.Succeeded);
        Assert.Null(await save.HandleAsync(Guid.NewGuid(), new PanoramaView(0, 0, 60), CancellationToken.None));

        var other = Plan();
        var photo = (await RoomPhotos().HandleAsync(other.Id, new PlanPhotoRequest(TestImages.Create(1280, 960), PhotoStyle.AsBuilt), new PhotoRun(null, "one"), CancellationToken.None))!.Value;

        Assert.Equal(DesignApp.Application.Constants.Messages.NoPanorama,
            (await save.HandleAsync(photo.Id, new PanoramaView(0, 0, 60), CancellationToken.None))!.Error);
    }

    [Fact]
    public async Task A_realistic_panorama_goes_into_the_runs_room_copying_every_object_from_its_first_photo()
    {
        var plan = Plan();
        var there = new ItemBox(0, 0.1, 0.2, 0.5, 0.8);
        var spot = new OutlinePoint(200, 300);
        var first = (await RoomPhotos().HandleAsync(plan.Id, new PlanPhotoRequest(TestImages.Create(1280, 960), PhotoStyle.AsBuilt, Boxes: [there]),
            new PhotoRun(null, "back", Look: PhotoLook.Realistic), CancellationToken.None))!.Value;
        var other = Plan();
        var elsewhere = (await RoomPhotos().HandleAsync(other.Id, new PlanPhotoRequest(TestImages.Create(1280, 960), PhotoStyle.AsBuilt),
            new PhotoRun(null, "back"), CancellationToken.None))!.Value;

        var made = await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, spot, Boxes: [new ItemBox(0, 0.4, 0.5, 0.6, 0.7)]),
            new PanoramaRun(null, PhotoLook.Realistic, first.Id, [there]), CancellationToken.None);
        var copied = Assert.Single(_images.Calls[2].Boxes!);

        // The 360-degree photo is sent the run's first photo, and each object's box there, so it shows the same room; it
        // goes into that room, whose photo stays the first view.
        Assert.True(made!.Succeeded, made.Error);
        Assert.Equal(first.Id, made.Value.Id);
        Assert.NotNull(made.Value.Panorama);
        Assert.Equal(first.PhotoKey, made.Value.PhotoKey);
        Assert.Equal(2, _rooms.Takes.Count(t => t.RoomId == first.Id));
        Assert.Equal(_storage.Files[Assert.Single(_rooms.Takes, t => t.Note == "back" && t.RoomId == first.Id).Key].Content, _images.References[2]);
        Assert.Equal(new SourceBox(0.1, 0.2, 0.5, 0.8), copied.FromReference);
        Assert.Contains("The second image is a photograph of this same room from one view", _images.Calls[2].Prompt, StringComparison.Ordinal);
        Assert.DoesNotContain("(#", _images.Calls[2].Prompt, StringComparison.Ordinal);
        // Another plan's room, a missing one, or reference boxes off the plan are refused.
        Assert.Equal(DesignApp.Application.Constants.Messages.NotThisPlansRoom, (await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, spot),
            new PanoramaRun(null, PhotoLook.Realistic, elsewhere.Id), CancellationToken.None))!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.NotThisPlansRoom, (await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, spot),
            new PanoramaRun(null, PhotoLook.Realistic, Guid.NewGuid()), CancellationToken.None))!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.PhotoBoxes, (await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, spot),
            new PanoramaRun(null, PhotoLook.Realistic, first.Id, [new ItemBox(4, 0.1, 0.1, 0.2, 0.2)]), CancellationToken.None))!.Error);
    }

    [Fact]
    public async Task The_first_view_looks_where_the_panorama_starts_and_a_start_facing_the_seam_is_refused()
    {
        var plan = Plan();
        var generate = Generator();

        var room = (await generate.HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, new OutlinePoint(200, 300), StartYaw: 45), new PanoramaRun(null), CancellationToken.None))!.Value;

        Assert.Equal(45, room.Panorama!.StartYaw);
        Assert.Equal("360° view, 45° right", Assert.Single(_rooms.Takes).Note);
        Assert.Equal(DesignApp.Application.Constants.Messages.PanoramaStart,
            (await generate.HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, new OutlinePoint(200, 300), StartYaw: 150), new PanoramaRun(null), CancellationToken.None))!.Error);
    }

    [Fact]
    public async Task Deleting_a_room_deletes_its_panorama_too()
    {
        var plan = Plan();
        var room = (await Generator().HandleAsync(plan.Id, new PanoramaRequest(_guide, PhotoStyle.AsBuilt, new OutlinePoint(200, 300)), new PanoramaRun(null), CancellationToken.None))!.Value;
        var key = room.Panorama!.Key;

        Assert.True(_storage.Files.ContainsKey(key));
        await new RoomRemover(_rooms, _storage, NullLogger<RoomRemover>.Instance).DeleteAsync([room], CancellationToken.None);

        Assert.False(_storage.Files.ContainsKey(key));
    }

    [Theory]
    [InlineData(45, 0, "blue")]
    [InlineData(-45, 0, "green")]
    [InlineData(135, 0, "yellow")]
    [InlineData(-135, 0, "red")]
    [InlineData(0, 80, "white")]
    public void A_view_looks_where_it_is_turned_and_tilted(double yaw, double pitch, string expected)
    {
        // Columns by quarter (behind-left, left, right, behind-right) and a white band across the top.
        var colors = new Dictionary<string, SKColor>
        {
            ["red"] = new(220, 30, 30), ["green"] = new(30, 200, 60), ["blue"] = new(30, 60, 220), ["yellow"] = new(230, 210, 40), ["white"] = SKColors.White,
        };
        using var bitmap = new SKBitmap(720, 360);

        using (var canvas = new SKCanvas(bitmap))
        {
            string[] quarters = ["red", "green", "blue", "yellow"];

            for (var q = 0; q < 4; q++)
            {
                using var paint = new SKPaint { Color = colors[quarters[q]] };

                canvas.DrawRect(q * 180, 0, 180, 360, paint);
            }

            using var top = new SKPaint { Color = SKColors.White };

            canvas.DrawRect(0, 0, 720, 30, top);
        }

        using var encoded = SKImage.FromBitmap(bitmap).Encode(SKEncodedImageFormat.Png, 100);
        var cut = _imaging.Cut(encoded.ToArray(), new PanoramaView(yaw, pitch, 20), 40, 30);
        using var view = SKBitmap.Decode(cut);
        var middle = view.GetPixel(20, 15);
        var nearest = colors.MinBy(c => Math.Abs(c.Value.Red - middle.Red) + Math.Abs(c.Value.Green - middle.Green) + Math.Abs(c.Value.Blue - middle.Blue)).Key;

        Assert.Equal(expected, nearest);
    }

    /// <summary>A 4 x 5 m living room with a decorated sofa, owned by user-1.</summary>
    private RoomPlan Plan()
    {
        var plan = RoomPlan.Create(Guid.CreateVersion7(Now), "user-1", "", RoomType.LivingRoom, 4, 5, 2.6, HexColor.Parse("#E8E2D6"), HexColor.Parse("#B89B7A"),
            FloorType.Wood, AiMode.Fake, Now);

        plan.Update("", 4, 5, 2.6, plan.WallColor, plan.FloorColor, FloorType.Wood, PlanWall.Back,
            [new PlanItem("sofa", ItemShape.Sofa, 200, 80, 220, 95, 85, 0, Grey, decorations: new ItemDecorations(["cushions"]))], Now);
        _plans.Add(plan);

        return plan;
    }

    /// <summary>The fake AI with the recording image model.</summary>
    private FixedAiProviders Ai()
    {
        return new FixedAiProviders(null, _images);
    }

    /// <summary>The photo store over the fake storage and a real photo processor.</summary>
    private TakeStore Takes()
    {
        return new TakeStore(new SkiaPhotoProcessor(), _storage, _clock);
    }

    /// <summary>The shared plan photo helpers for a user, over the fakes.</summary>
    /// <param name="user">The current user.</param>
    private PlanPhotos Photos(string user)
    {
        return new PlanPhotos(_rooms, new FixedUser(user), new PlanDesigns(_designs, _plans, _clock), new RoomRemover(_rooms, _storage, NullLogger<RoomRemover>.Instance), NullLogger<PlanPhotos>.Instance);
    }

    /// <summary>The use case making a Generate run's photos, for the first user.</summary>
    private GeneratePlanRoom RoomPhotos()
    {
        return new GeneratePlanRoom(new EmbeddedObjectCatalog(), _plans, _rooms, new FixedUser("user-1"), Ai(), Takes(), Photos("user-1"), new SkiaPhotoColors(NullLogger<SkiaPhotoColors>.Instance), _clock, new SkiaProductReferenceSheet(), new UploadedPhotoReferences(new FakeProducts(), _storage, new SkiaProductReferenceSheet()));
    }

    /// <summary>The panorama use case for a user.</summary>
    /// <param name="user">The current user.</param>
    /// <param name="image">An override for the fake image generator.</param>
    private GeneratePlanPanorama Generator(string user = "user-1", IImageGenerator? image = null, IRoomPanoramaRenderer? renderer = null, bool gpt = false)
    {
        return new GeneratePlanPanorama(new EmbeddedObjectCatalog(), _plans, _rooms, new FixedUser(user), image is null ? Ai() : new FixedAiProviders(null, image), _imaging, _storage, Takes(), Photos(user), _colors, _clock, renderer, new PanoramaSettings(gpt));
    }
}
