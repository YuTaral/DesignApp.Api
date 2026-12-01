using DesignApp.Application.Helpers;
using DesignApp.Application.UseCases;
using DesignApp.Infrastructure.Ai;
using DesignApp.Infrastructure.Ai.Fakes;
using DesignApp.Infrastructure.Builder;
using DesignApp.Infrastructure.Library;
using DesignApp.Infrastructure.Photos;
using Microsoft.Extensions.Options;
using SkiaSharp;

using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Rooms;

/// <summary>
/// The built-in library: every embedded layout is a readable photo of the size listed, and opening a layout copies its
/// photo into a room of the visitor that is read into a plan (and cleans the photo up when the room can't be saved).
/// </summary>
public class LibraryTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 12, 9, 0, 0, TimeSpan.Zero);
    private static readonly EmbeddedLibrary Library = new();

    private readonly FakeStorage _storage = new();
    private readonly FakeRooms _rooms = new();
    private readonly FakePlans _plans = new();
    private readonly FakeDesigns _designs = new();

    /// <summary>The use case wired to this test's fakes, the real embedded library and the fake photo reader.</summary>
    /// <param name="user">The visitor.</param>
    private BuildPlanFromLibrary CreateBuild(string user = "user-1")
    {
        var clock = new FixedClock(Now);
        var ai = new FixedAiProviders(photoPlanner: new FakePhotoPlanner(Options.Create(new AiOptions { UseFakes = true })));
        var fromRoom = new BuildPlanFromRoom(_rooms, _plans, _storage, new SkiaRoomImaging(), ai, new EmbeddedObjectCatalog(), new FixedUser(user), clock,
            new PlanDesigns(_designs, _plans, clock));

        return new BuildPlanFromLibrary(Library, _storage, _rooms, new FixedUser(user), clock, fromRoom);
    }

    [Fact]
    public void The_library_has_at_least_one_design_with_rooms_and_layouts()
    {
        Assert.NotEmpty(Library.Designs);
        Assert.All(Library.Designs, d => Assert.All(d.Rooms, r => Assert.NotEmpty(r.Layouts)));
    }

    [Fact]
    public void Every_file_belongs_to_a_listed_layout()
    {
        var expected = Library.Designs
            .SelectMany(d => d.Rooms.SelectMany(r => r.Layouts.Select(l => $"{d.Id}/{r.Id}/{l.Id}.jpg")).Append($"{d.Id}/design.json"))
            .Order(StringComparer.Ordinal);

        Assert.Equal(expected, Library.Files.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Every_layout_is_a_photo_of_the_size_listed()
    {
        foreach (var design in Library.Designs)
        {
            foreach (var room in design.Rooms)
            {
                foreach (var layout in room.Layouts)
                {
                    using var photo = SKBitmap.Decode(Library.OpenPhoto(design.Id, room.Id, layout.Id));

                    Assert.True(photo is not null, $"{design.Id}/{room.Id}/{layout.Id}: the photo can't be decoded.");
                    Assert.Equal((layout.Width, layout.Height), (photo.Width, photo.Height));
                }
            }
        }
    }

    [Fact]
    public void A_thumbnail_is_a_small_copy_of_the_photo_with_the_same_shape()
    {
        var design = Library.Designs[0];
        var room = design.Rooms[0];
        var layout = room.Layouts[0];

        var first = Library.Thumbnail(design.Id, room.Id, layout.Id);

        using var thumbnail = SKBitmap.Decode(first);

        Assert.Equal(640, thumbnail.Width);
        Assert.True(Math.Abs((double)thumbnail.Width / thumbnail.Height - (double)layout.Width / layout.Height) < 0.01);
        Assert.Same(first, Library.Thumbnail(design.Id, room.Id, layout.Id)); // made once
        Assert.Throws<KeyNotFoundException>(() => Library.Thumbnail(design.Id, room.Id, "no-such-layout"));
    }

    [Fact]
    public void A_cover_shows_two_rows_of_three_rooms()
    {
        var design = Library.Designs[0];

        var first = Library.Cover(design.Id);

        using var cover = SKBitmap.Decode(first);

        Assert.Equal((3 * 400 + 2 * 4, 2 * 300 + 4), (cover.Width, cover.Height));
        Assert.Same(first, Library.Cover(design.Id)); // made once
        Assert.Throws<KeyNotFoundException>(() => Library.Cover("no-such-design"));
    }

    [Fact]
    public async Task A_layout_is_read_into_a_plan_linked_to_a_room_with_its_photo()
    {
        var design = Library.Designs[0];
        var source = design.Rooms[0];
        var layout = source.Layouts[^1];

        var outcome = await CreateBuild().HandleAsync(design.Id, source.Id, layout.Id, AiMode.Real, null, null, CancellationToken.None);

        Assert.True(outcome!.Succeeded, outcome.Error);
        var room = Assert.Single(_rooms.Saved);

        Assert.Equal(("user-1", $"{design.Id}/{source.Id}/{layout.Id}", AiMode.Real), (room.OwnerId, room.LibraryRoom, room.AiMode));
        Assert.Equal((layout.Width, layout.Height), (room.Width, room.Height));
        Assert.Equal([DesignApp.Application.Constants.Rooms.PhotoKey(room.Id)], _storage.Files.Keys);
        Assert.Equal((room.Id, "user-1", AiMode.Real), (outcome.Value.Plan.FromRoomId, outcome.Value.Plan.OwnerId, outcome.Value.Plan.AiMode));
        Assert.NotEmpty(outcome.Value.Plan.Items);
    }

    [Fact]
    public async Task A_guest_can_read_a_layout_too()
    {
        var design = Library.Designs[0];
        var source = design.Rooms[0];

        var outcome = await CreateBuild("guest:1").HandleAsync(design.Id, source.Id, source.Layouts[0].Id, AiMode.Fake, null, null, CancellationToken.None);

        Assert.True(outcome!.Succeeded, outcome.Error);
        Assert.Equal("guest:1", Assert.Single(_rooms.Saved).OwnerId);
    }

    [Fact]
    public async Task An_unknown_layout_room_or_design_reads_nothing()
    {
        var design = Library.Designs[0];
        var room = design.Rooms[0];
        var build = CreateBuild();

        Assert.Null(await build.HandleAsync(design.Id, room.Id, "no-such-layout", AiMode.Fake, null, null, CancellationToken.None));
        Assert.Null(await build.HandleAsync(design.Id, "no-such-room", room.Layouts[0].Id, AiMode.Fake, null, null, CancellationToken.None));
        Assert.Null(await build.HandleAsync("no-such-design", room.Id, room.Layouts[0].Id, AiMode.Fake, null, null, CancellationToken.None));
        Assert.Empty(_storage.Files);
        Assert.Empty(_rooms.Saved);
    }

    [Fact]
    public async Task A_copy_that_cannot_be_saved_leaves_no_photo()
    {
        var design = Library.Designs[0];

        _rooms.FailOnSave = true;

        await Assert.ThrowsAnyAsync<Exception>(() => CreateBuild().HandleAsync(design.Id, design.Rooms[0].Id, design.Rooms[0].Layouts[0].Id, AiMode.Fake, null, null,
            CancellationToken.None));

        Assert.Empty(_storage.Files);
    }
}
