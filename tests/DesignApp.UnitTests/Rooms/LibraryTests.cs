using DesignApp.Infrastructure.Library;
using SkiaSharp;

namespace DesignApp.UnitTests.Rooms;

/// <summary>
/// The built-in library: every embedded layout is a readable photo of the size listed, with its thumbnails and covers.
/// </summary>
public class LibraryTests
{
    private static readonly EmbeddedLibrary Library = new();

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
}
