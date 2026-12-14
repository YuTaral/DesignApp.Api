using DesignApp.Application.Helpers;
using DesignApp.Application.UseCases;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Objects;
using Microsoft.Extensions.Logging.Abstractions;
using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Builder;

/// <summary>A user keeps a built room's latest photos only, and removing it from a design takes all of it out.</summary>
public class LatestPhotosTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    private readonly FakePlans _plans = new();
    private readonly FakeRooms _rooms = new();
    private readonly FakeDesigns _designs = new();
    private readonly FakeFloors _floors = new();
    private readonly FakeStorage _storage = new();

    [Fact]
    public async Task A_new_set_of_photos_takes_the_old_ones_place_in_the_design()
    {
        var plan = Plan("user-1");
        var first = await Photograph(plan, Now);
        var design = Assert.Single(_designs.All);
        var other = await Photograph(Plan("user-1", design.Id), Now.AddMinutes(1));

        var second = await Photograph(plan, Now.AddMinutes(2));

        Assert.Equal([second.Id, other.Id], design.Rooms.OrderBy(r => r.Position).Select(r => r.RoomId));
        Assert.DoesNotContain(first, _rooms.Saved);
        Assert.False(_storage.Files.ContainsKey(first.PhotoKey));
        Assert.True(_storage.Files.ContainsKey(second.PhotoKey));
    }

    [Fact]
    public async Task A_guest_keeps_every_set()
    {
        var plan = Plan("guest:1");

        var first = await Photograph(plan, Now);
        var second = await Photograph(plan, Now.AddMinutes(1));

        Assert.Equal([first, second], _rooms.Saved);
    }

    [Fact]
    public async Task Removing_a_built_room_deletes_its_photos_and_takes_it_off_the_floors()
    {
        var plan = Plan("user-1");
        var room = await Photograph(plan, Now);
        var design = Assert.Single(_designs.All);
        var other = await Photograph(Plan("user-1", design.Id), Now.AddMinutes(1));
        var floor = Floor.Create("user-1", design.Id, "Ground floor", Now);
        var remove = new RemoveRoomFromDesign(_rooms, _designs, Remover(), _plans, _floors, new FixedUser("user-1"), new FixedClock(Now));

        floor.Arrange([new FloorRoom(plan.Id, 0, 0, 0)], Now);
        _floors.Add(floor);

        await remove.HandleAsync(design.Id, room.Id, CancellationToken.None);

        Assert.Equal(other.Id, Assert.Single(design.Rooms).RoomId);
        Assert.DoesNotContain(room, _rooms.Saved);
        Assert.False(_storage.Files.ContainsKey(room.PhotoKey));
        Assert.Empty(floor.Rooms);
        Assert.Null(plan.DesignId);
    }

    /// <summary>A plan, saved, in a design when one is given.</summary>
    /// <param name="owner">The owner.</param>
    /// <param name="designId">The design.</param>
    [Fact]
    public async Task Only_old_rooms_without_a_photo_are_cleaned_up()
    {
        var owner = "user-1";
        var photographed = Plan(owner, null);
        var unfinished = Plan(owner, null);
        _plans.Photographed = id => id == photographed.Id;
        var soon = new DeleteUnfinishedPlans(_plans, new FixedClock(unfinished.UpdatedAt + TimeSpan.FromHours(1)));
        var later = new DeleteUnfinishedPlans(_plans, new FixedClock(unfinished.UpdatedAt + TimeSpan.FromHours(25)));

        Assert.Equal(0, await soon.HandleAsync(CancellationToken.None));
        Assert.Equal(1, await later.HandleAsync(CancellationToken.None));
        var left = await _plans.ListByOwnerAsync(owner, CancellationToken.None);
        Assert.Equal(photographed.Id, Assert.Single(left).Id);
    }

    private RoomPlan Plan(string owner, Guid? designId = null)
    {
        var plan = RoomPlan.Create(Guid.NewGuid(), owner, "", RoomType.LivingRoom, 4, 5, 2.6, HexColor.Parse("#E8E2D6"), HexColor.Parse("#B89B7A"), FloorType.Wood, AiMode.Fake, Now);

        if (designId is Guid id)
        {
            plan.UseDesign(id);
        }

        _plans.Add(plan);

        return plan;
    }

    /// <summary>A new room of the plan's photos, saved with its file and placed as Generate places it.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="at">When it is made.</param>
    private async Task<Room> Photograph(RoomPlan plan, DateTimeOffset at)
    {
        var clock = new FixedClock(at);
        var id = Guid.CreateVersion7(at);
        var key = $"{id}/photo.jpg";
        var take = PhotoTake.Create(Guid.CreateVersion7(at), id, key, 1280, 960, "", null, at);
        var room = Room.FromPlan(id, plan.OwnerId, key, take, at, AiMode.Fake, plan.Id);
        var photos = new PlanPhotos(_rooms, new FixedUser(plan.OwnerId), new PlanDesigns(_designs, _plans, clock), Remover(), NullLogger<PlanPhotos>.Instance);

        using (var content = new MemoryStream([1]))
        {
            await _storage.SaveAsync(key, content, "image/jpeg", CancellationToken.None);
        }

        _rooms.Add(room);
        await _rooms.SaveChangesAsync(CancellationToken.None);
        await photos.PlaceAsync(plan, room, null, CancellationToken.None);

        return room;
    }

    /// <summary>The room remover over the fakes.</summary>
    private RoomRemover Remover()
    {
        return new RoomRemover(_rooms, _storage, NullLogger<RoomRemover>.Instance);
    }
}
