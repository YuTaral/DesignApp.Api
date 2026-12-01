using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;

using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Domain;

/// <summary>A room: a photo of the user's, with the plan, photos or panorama it has.</summary>
public class RoomTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 3, 12, 0, 0, TimeSpan.Zero);

    /// <summary>An uploaded room.</summary>
    /// <param name="ownerId">Who owns the room.</param>
    internal static Room UploadedRoom(string ownerId = "user-1")
    {
        return Room.Upload(Guid.CreateVersion7(), ownerId, "rooms/photo.jpg", 1600, 1200, Now);
    }

    [Fact]
    public void An_upload_keeps_its_photo_and_its_ai()
    {
        var room = Room.Upload(Guid.CreateVersion7(), "user-1", "rooms/photo.jpg", 1600, 1200, Now, AiMode.Real);

        Assert.Equal(("rooms/photo.jpg", 1600, 1200, Now, AiMode.Real), (room.PhotoKey, room.Width, room.Height, room.CreatedAt, room.AiMode));
        Assert.Null(room.LibraryRoom);
        Assert.Null(room.PlanId);
        Assert.Null(room.ChosenTakeId);
    }

    [Fact]
    public void Upload_rejects_an_empty_id()
    {
        Assert.Throws<DomainException>(() => Room.Upload(Guid.Empty, "user-1", "rooms/photo.jpg", 1600, 1200, Now));
    }

    [Theory]
    [InlineData(0, 1200)]
    [InlineData(1600, -1)]
    public void Upload_rejects_a_photo_without_a_size(int width, int height)
    {
        Assert.Throws<DomainException>(() => Room.Upload(Guid.CreateVersion7(), "user-1", "rooms/photo.jpg", width, height, Now));
    }

    [Fact]
    public void A_library_room_is_a_photo_room_tagged_with_its_layout()
    {
        var room = Room.FromLibrary(Guid.CreateVersion7(), "user-1", "rooms/photo.jpg", 1536, 1152, Now, "minimalist/kitchen/2", AiMode.Real);

        Assert.Equal(("minimalist/kitchen/2", AiMode.Real, 1536, 1152), (room.LibraryRoom, room.AiMode, room.Width, room.Height));
        Assert.Null(room.PlanId);
    }

    [Fact]
    public void Choosing_a_photo_only_changes_the_photo()
    {
        var room = UploadedRoom();
        var take = PhotoTake.Create(Guid.CreateVersion7(Now), room.Id, "takes/a.jpg", 1024, 768, "", null, Now);

        room.ChooseTake(take);

        Assert.Equal((take.Id, 1024, 768), (room.ChosenTakeId, room.Width, room.Height));
        Assert.NotNull(room.PhotoSetId);
        Assert.Equal(("rooms/photo.jpg", Now, AiMode.Fake), (room.PhotoKey, room.CreatedAt, room.AiMode));
    }

    [Fact]
    public void A_photo_of_another_room_cannot_be_chosen()
    {
        var room = UploadedRoom();

        Assert.Throws<DomainException>(() => room.ChooseTake(PhotoTake.Create(Guid.NewGuid(), Guid.NewGuid(), "c.jpg", 10, 10, "", null, Now)));
    }

    [Fact]
    public void A_room_moves_to_the_account_its_guest_signs_in_to()
    {
        var room = UploadedRoom("guest-1");

        room.TransferTo("user-1");

        Assert.Equal("user-1", room.OwnerId);
    }
}
