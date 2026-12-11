using DesignApp.Application.Helpers;
using DesignApp.Application.Objects;
using DesignApp.Application.UseCases;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;
using DesignApp.Infrastructure.Ai;
using DesignApp.Infrastructure.Ai.Fakes;
using DesignApp.Infrastructure.Photos;
using DesignApp.Tests;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Builder;

/// <summary>
/// A Generate run's photos as one room: the room and its photos to choose from, the plan's own design, changes the AI
/// makes to a photo, and choosing which photo is the room's.
/// </summary>
public class PhotoTakeTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 18, 9, 0, 0, TimeSpan.Zero);
    private static readonly IOptions<AiOptions> NoDelay = Options.Create(new AiOptions { UseFakes = true });

    private readonly FakePlans _plans = new();
    private readonly FakeRooms _rooms = new();
    private readonly FakeDesigns _designs = new();
    private readonly FakeStorage _storage = new();
    private readonly FixedClock _clock = new(Now);
    private readonly byte[] _guide = TestImages.Create(1280, 960);

    [Fact]
    public async Task A_runs_photos_are_one_room_its_first_photo_the_rooms()
    {
        var plan = Plan("user-1");
        var generate = Generator("user-1");

        var first = await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "Back wall, from the middle"), CancellationToken.None);
        var room = first!.Value;
        var firstTake = Assert.Single(_rooms.Takes);

        Assert.Equal((plan.Id, firstTake.Id), (room.PlanId!.Value, room.ChosenTakeId!.Value));
        Assert.Equal("Back wall, from the middle", firstTake.Note);
        Assert.True(_storage.Files.ContainsKey(firstTake.Key));
        Assert.Equal(_storage.Files[firstTake.Key].Content, _storage.Files[room.PhotoKey].Content);

        // The run's other photos go into the same room; the room keeps its photo.
        var second = await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(room.Id, "Right wall"), CancellationToken.None);

        Assert.Same(room, second!.Value);
        Assert.Equal(2, _rooms.Takes.Count);
        Assert.Equal(firstTake.Id, room.ChosenTakeId);
        Assert.Single(_rooms.Saved);

        // Another plan's room, and too long a note, are refused before any photo is made.
        var other = Plan("user-1");

        Assert.Equal(DesignApp.Application.Constants.Messages.NotThisPlansRoom,
            (await generate.HandleAsync(other.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(room.Id, null), CancellationToken.None))!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.PhotoNote,
            (await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, new string('x', 501)), CancellationToken.None))!.Error);
    }

    [Fact]
    public async Task A_run_can_choose_its_own_ai_instead_of_the_plans()
    {
        var plan = Plan("user-1");
        var generate = Generator("user-1");

        var own = (await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "own"), CancellationToken.None))!.Value;
        var chosen = (await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "chosen", Ai: AiMode.Real), CancellationToken.None))!.Value;

        Assert.Equal(plan.AiMode, own.AiMode);
        Assert.Equal(AiMode.Real, chosen.AiMode);
    }

    [Fact]
    public async Task A_signed_in_users_runs_go_into_the_plans_own_design_and_a_guests_into_none()
    {
        var plan = Plan("user-1");
        var generate = Generator("user-1");

        var one = (await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "one"), CancellationToken.None))!.Value;
        var two = (await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "two"), CancellationToken.None))!.Value;
        var design = Assert.Single(_designs.All);

        Assert.Equal(design.Id, plan.DesignId);
        Assert.Equal("Living room", design.Name);
        Assert.Equal([one.Id, two.Id], design.Rooms.Select(r => r.RoomId));

        // A deleted design is made again; a room already in it isn't added twice.
        _designs.All.Clear();
        var saved = await new SaveRoomToPlanDesign(_rooms, _plans, Designs(), new FixedUser("user-1")).HandleAsync(one.Id, CancellationToken.None);

        Assert.Equal(Assert.Single(_designs.All).Id, saved!.Value);
        Assert.True((await new SaveRoomToPlanDesign(_rooms, _plans, Designs(), new FixedUser("user-1")).HandleAsync(one.Id, CancellationToken.None))!.Succeeded);
        Assert.Single(_designs.All[0].Rooms);

        var guest = GuestIds.New();
        var guestPlan = Plan(guest);

        Assert.True((await Generator(guest).HandleAsync(guestPlan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, ""), CancellationToken.None))!.Succeeded);
        Assert.Null(guestPlan.DesignId);
        Assert.Single(_designs.All);
    }

    [Fact]
    public async Task A_run_replacing_a_room_takes_its_place_in_the_design_and_deletes_it()
    {
        var plan = Plan("user-1");
        var generate = Generator("user-1");

        var one = (await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "one"), CancellationToken.None))!.Value;
        var two = (await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "two"), CancellationToken.None))!.Value;
        var oldFiles = _rooms.Takes.Where(t => t.RoomId == one.Id).Select(t => t.Key).Append(one.PhotoKey).ToList();
        var design = Assert.Single(_designs.All);
        var three = (await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "three", one.Id), CancellationToken.None))!.Value;

        // The new room is where the old one was; the old room and its files are gone.
        Assert.Equal([three.Id, two.Id], design.Rooms.Select(r => r.RoomId));
        Assert.Null(await _rooms.FindAsync(one.Id, "user-1", CancellationToken.None));
        Assert.DoesNotContain(oldFiles, _storage.Files.ContainsKey);
        Assert.NotNull(await _rooms.FindAsync(two.Id, "user-1", CancellationToken.None));

        // A room gone already, or another plan's, is refused before any photo is made.
        var other = Plan("user-1");
        var otherRoom = (await generate.HandleAsync(other.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "other"), CancellationToken.None))!.Value;
        var made = _rooms.Takes.Count;

        Assert.Equal(DesignApp.Application.Constants.Messages.ReplacedRoomMissing,
            (await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "again", one.Id), CancellationToken.None))!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.NotThisPlansRoom,
            (await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "theirs", otherRoom.Id), CancellationToken.None))!.Error);
        Assert.Equal(made, _rooms.Takes.Count);
    }

    [Fact]
    public async Task A_change_makes_a_new_photo_of_the_room_from_the_one_changed()
    {
        var room = (await Generator("user-1").HandleAsync(Plan("user-1").Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "view"), CancellationToken.None))!.Value;
        var images = new RecordingImageGenerator();
        var change = new ChangeRoomTake(_rooms, new FixedUser("user-1"), Ai(images), Takes());
        var original = Assert.Single(_rooms.Takes);

        var made = await change.HandleAsync(room.Id, original.Id, "  make the sofa green velvet ", CancellationToken.None);

        Assert.True(made!.Succeeded, made.Error);
        Assert.Equal(("make the sofa green velvet", original.Id), (made.Value.Note, made.Value.ChangedFrom!.Value));
        Assert.Equal(2, _rooms.Takes.Count);
        Assert.Contains("make the sofa green velvet", Assert.Single(images.Calls).Prompt, StringComparison.Ordinal);
        Assert.Equal(original.Id, room.ChosenTakeId); // the room's photo stays as it is

        Assert.Equal(DesignApp.Application.Constants.Messages.ChangeWords, (await change.HandleAsync(room.Id, original.Id, " ", CancellationToken.None))!.Error);
        Assert.Equal(DesignApp.Application.Constants.Messages.ChangeWords, (await change.HandleAsync(room.Id, original.Id, new string('x', 501), CancellationToken.None))!.Error);
        Assert.Null(await change.HandleAsync(room.Id, Guid.NewGuid(), "warmer", CancellationToken.None));
        Assert.Null(await new ChangeRoomTake(_rooms, new FixedUser("someone-else"), Ai(images), Takes()).HandleAsync(room.Id, original.Id, "warmer", CancellationToken.None));
    }

    [Fact]
    public async Task Deleting_a_photo_removes_its_file_and_the_rooms_own_photo_passes_to_the_next()
    {
        var plan = Plan("user-1");
        var generate = Generator("user-1");
        var room = (await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "one"), CancellationToken.None))!.Value;

        await generate.HandleAsync(plan.Id, TestImages.Create(1600, 900), null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(room.Id, "two"), CancellationToken.None);
        var (first, second) = (_rooms.Takes[0], _rooms.Takes[1]);
        var delete = new DeleteRoomTake(_rooms, new FixedUser("user-1"), Takes(), _storage, NullLogger<DeleteRoomTake>.Instance);

        // The room's own photo (the first): the second becomes the room's photo, and the first's file goes.
        var deleted = await delete.HandleAsync(room.Id, first.Id, CancellationToken.None);

        Assert.True(deleted!.Succeeded, deleted.Error);
        Assert.Equal([second.Id], _rooms.Takes.Select(t => t.Id));
        Assert.Equal((second.Id, 1600, 900), (room.ChosenTakeId!.Value, room.Width, room.Height));
        Assert.False(_storage.Files.ContainsKey(first.Key));
        Assert.Equal(_storage.Files[second.Key].Content, _storage.Files[room.PhotoKey].Content);

        // The last photo stays; another user's room, or an unknown photo, isn't found.
        Assert.Equal(DesignApp.Application.Constants.Messages.LastTake, (await delete.HandleAsync(room.Id, second.Id, CancellationToken.None))!.Error);
        Assert.Null(await delete.HandleAsync(room.Id, Guid.NewGuid(), CancellationToken.None));
        Assert.Null(await new DeleteRoomTake(_rooms, new FixedUser("user-2"), Takes(), _storage, NullLogger<DeleteRoomTake>.Instance)
            .HandleAsync(room.Id, second.Id, CancellationToken.None));
        Assert.Single(_rooms.Takes);
    }

    [Fact]
    public async Task Choosing_another_photo_makes_it_the_rooms_photo()
    {
        var plan = Plan("user-1");
        var generate = Generator("user-1");
        var room = (await generate.HandleAsync(plan.Id, _guide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(null, "one"), CancellationToken.None))!.Value;
        var wide = TestImages.Create(1600, 900);

        await generate.HandleAsync(plan.Id, wide, null, PhotoStyle.AsBuilt, null, null, null, null, new PhotoRun(room.Id, "two"), CancellationToken.None);
        var second = _rooms.Takes[1];
        var choose = new ChooseRoomTake(_rooms, new FixedUser("user-1"), Takes());
        var set = room.PhotoSetId;

        var chosen = await choose.HandleAsync(room.Id, second.Id, CancellationToken.None);

        Assert.True(chosen!.Succeeded, chosen.Error);
        Assert.Equal((second.Id, second.Width, second.Height), (room.ChosenTakeId!.Value, room.Width, room.Height));
        Assert.Equal(_storage.Files[second.Key].Content, _storage.Files[room.PhotoKey].Content);
        Assert.NotEqual(set, room.PhotoSetId);
        Assert.Equal((plan.Id, AiMode.Fake), (room.PlanId!.Value, room.AiMode));

        // Choosing it again changes nothing; an unknown photo or another user's room is not found.
        set = room.PhotoSetId;
        Assert.True((await choose.HandleAsync(room.Id, second.Id, CancellationToken.None))!.Succeeded);
        Assert.Equal(set, room.PhotoSetId);
        Assert.Null(await choose.HandleAsync(room.Id, Guid.NewGuid(), CancellationToken.None));
        Assert.Null(await new ChooseRoomTake(_rooms, new FixedUser("user-2"), Takes()).HandleAsync(room.Id, second.Id, CancellationToken.None));
    }

    /// <summary>A plan with a sofa, owned by a user.</summary>
    /// <param name="owner">The owner.</param>
    private RoomPlan Plan(string owner)
    {
        var plan = RoomPlan.Create(Guid.NewGuid(), owner, "", RoomType.LivingRoom, 4, 5, 2.6, HexColor.Parse("#E8E2D6"), HexColor.Parse("#B89B7A"), FloorType.Wood, AiMode.Fake, Now);

        plan.Update("", 4, 5, 2.6, plan.WallColor, plan.FloorColor, FloorType.Wood, PlanWall.Back,
            [new PlanItem("sofa", ItemShape.Sofa, 200, 80, 220, 95, 85, 0, HexColor.Parse("#8A8580"))], Now);
        _plans.Add(plan);

        return plan;
    }

    /// <summary>The fake AI, with an image model.</summary>
    /// <param name="images">The image model, if not the fake one.</param>
    private static FixedAiProviders Ai(Application.Interfaces.IImageGenerator? images = null)
    {
        return new FixedAiProviders(null, images ?? new FakeImageGenerator(NoDelay));
    }

    /// <summary>The photo store over the fake storage and a real photo processor.</summary>
    private TakeStore Takes()
    {
        return new TakeStore(new SkiaPhotoProcessor(), _storage, _clock);
    }

    /// <summary>The plan's design helper over the fake designs.</summary>
    private PlanDesigns Designs()
    {
        return new PlanDesigns(_designs, _plans, _clock);
    }

    /// <summary>The shared plan photo helpers for a user, over the fakes.</summary>
    /// <param name="user">The current user.</param>
    private PlanPhotos Photos(string user)
    {
        return new PlanPhotos(_rooms, new FixedUser(user), Designs(), new RoomRemover(_rooms, _storage, NullLogger<RoomRemover>.Instance), NullLogger<PlanPhotos>.Instance);
    }

    /// <summary>The generate use case for a user.</summary>
    /// <param name="user">The current user.</param>
    private GeneratePlanRoom Generator(string user)
    {
        return new GeneratePlanRoom(_plans, _rooms, new FixedUser(user), Ai(), Takes(), Photos(user), new SkiaPhotoColors(NullLogger<SkiaPhotoColors>.Instance), _clock, new SkiaProductReferenceSheet(), new UploadedPhotoReferences(new FakeProducts(), _storage, new SkiaProductReferenceSheet()));
    }
}
