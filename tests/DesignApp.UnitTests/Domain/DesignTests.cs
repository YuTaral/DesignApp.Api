using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;
using DesignApp.Domain.Objects;

namespace DesignApp.UnitTests.Domain;

/// <summary>Rules for designs (a name, a description and one or more rooms), and for parsing colors.</summary>
public class DesignTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 3, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_stores_trimmed_details_and_the_first_room()
    {
        var room = RoomTests.UploadedRoom();

        var design = Design.Create(room, "user-1", "  Warm living room  ", "  Terracotta and oak  ", Now);

        Assert.Equal(("Warm living room", "Terracotta and oak", Now, Now), (design.Name, design.Description, design.CreatedAt, design.UpdatedAt));
        Assert.Equal(room.Id, Assert.Single(design.Rooms).RoomId);
    }

    [Fact]
    public void The_description_is_optional_and_limited()
    {
        var design = Design.Create(RoomTests.UploadedRoom(), "user-1", "Draft", null, Now);

        Assert.Equal("", design.Description);

        var error = Assert.Throws<DomainException>(() => design.Rename("Draft", new string('x', DesignApp.Domain.Constants.Designs.MaxDescriptionLength + 1), Now));

        Assert.Equal(DesignApp.Domain.Constants.Messages.DescriptionLength, error.Message);
    }

    [Fact]
    public void Rooms_are_added_in_order()
    {
        var first = RoomTests.UploadedRoom();
        var design = Design.Create(first, "user-1", "Flat", null, Now);
        var second = RoomTests.UploadedRoom();
        var third = RoomTests.UploadedRoom();

        design.AddRoom(second, Now.AddMinutes(1));
        design.AddRoom(third, Now.AddMinutes(2));

        Assert.Equal([first.Id, second.Id, third.Id], design.Rooms.Select(r => r.RoomId));
        Assert.Equal([0, 1, 2], design.Rooms.Select(r => r.Position));
        Assert.Equal(Now.AddMinutes(2), design.UpdatedAt);
    }

    [Fact]
    public void Only_your_own_rooms_once_each_and_up_to_the_limit()
    {
        var design = Design.Create(RoomTests.UploadedRoom(), "user-1", "Flat", null, Now);
        var room = RoomTests.UploadedRoom();

        design.AddRoom(room, Now);

        Assert.Equal(DesignApp.Domain.Constants.Messages.RoomAlreadyInThisDesign, Assert.Throws<DomainException>(() => design.AddRoom(room, Now)).Message);
        Assert.Equal(DesignApp.Domain.Constants.Messages.NotYourRoom,
            Assert.Throws<DomainException>(() => design.AddRoom(RoomTests.UploadedRoom(ownerId: "user-2"), Now)).Message);

        while (design.Rooms.Count < DesignApp.Domain.Constants.Designs.MaxRooms)
        {
            design.AddRoom(RoomTests.UploadedRoom(), Now);
        }

        Assert.Throws<DomainException>(() => design.AddRoom(RoomTests.UploadedRoom(), Now));
    }

    [Fact]
    public void A_room_can_be_removed_but_never_the_last_one()
    {
        var first = RoomTests.UploadedRoom();
        var design = Design.Create(first, "user-1", "Flat", null, Now);
        var second = RoomTests.UploadedRoom();

        design.AddRoom(second, Now);

        design.RemoveRoom(first.Id, Now);

        Assert.Equal([second.Id], design.Rooms.Select(r => r.RoomId));
        var error = Assert.Throws<DomainException>(() => design.RemoveRoom(second.Id, Now));

        Assert.Equal(DesignApp.Domain.Constants.Messages.LastRoom, error.Message);
    }

    [Fact]
    public void Cannot_design_someone_elses_room()
    {
        var room = RoomTests.UploadedRoom(ownerId: "user-1");

        Assert.Throws<DomainException>(() => Design.Create(room, "user-2", "Draft", null, Now));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Name_cannot_be_blank(string name)
    {
        var room = RoomTests.UploadedRoom();

        Assert.Throws<DomainException>(() => Design.Create(room, "user-1", name, null, Now));
    }

    [Theory]
    [InlineData("#c2552f", true)]
    [InlineData("#C2552F", true)]
    [InlineData("C2552F", false)]
    [InlineData("#C2552", false)]
    [InlineData("#GGGGGG", false)]
    [InlineData(null, false)]
    public void Hex_color_parsing(string? input, bool valid)
    {
        Assert.Equal(valid, HexColor.TryParse(input, out var color));

        if (valid)
        {
            Assert.Equal(input!.ToUpperInvariant(), color.Value);
        }
    }
}
