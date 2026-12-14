using DesignApp.Domain.Objects;
using DesignApp.Application.Helpers;
using DesignApp.Infrastructure.Builder;

using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Builder;

/// <summary>New furnished plans use editable product presets and keep their functional groups together.</summary>
public class StarterLayoutTests
{
    private readonly EmbeddedObjectCatalog _catalog = new();

    /// <summary>Check both sides of the work aisle and stool clearance boundaries.</summary>
    [Theory]
    [InlineData(3.39, 5, false)]
    [InlineData(4, 4.04, false)]
    [InlineData(4, 4.05, true)]
    [InlineData(4, 4.5, true)]
    [InlineData(6, 6.5, true)]
    public void Automatic_island_reserves_work_and_seating_aisles(double width, double length, bool fits)
    {
        var items = Automatic(RoomType.Kitchen, width, length);
        var island = items.SingleOrDefault(i => i.Label == "kitchen island");

        Assert.Equal(fits, island is not null);

        if (island is not null)
        {
            Assert.True(island.X - island.Width / 2 >= 110);
            Assert.True(island.Y - island.Depth / 2 >= 65 + 110);
            Assert.All(items.Where(i => i.Label == "bar stool"), i => Assert.True(length * 100 - i.Y - i.Depth / 2 >= 90));
        }
    }

    [Theory]
    [InlineData(2.4, 3.2, 120, 180)]
    [InlineData(2.6, 3.2, 120, 90)]
    [InlineData(2.89, 3.2, 120, 90)]
    [InlineData(2.9, 3.2, 160, 90)]
    [InlineData(4, 2.7, 120, 90)]
    [InlineData(6, 6.5, 160, 90)]
    public void Automatic_bed_respects_both_room_axes(double width, double length, double expected, int rotation)
    {
        var bed = Assert.Single(Automatic(RoomType.Bedroom, width, length), i => i.Shape == ItemShape.Bed);
        Assert.Equal(expected, bed.Width);
        Assert.Equal(rotation, bed.Rotation);
    }

    [Theory]
    [InlineData(2.6, 3.2, false, false)]
    [InlineData(4, 4.5, true, false)]
    [InlineData(4.1, 6.5, true, false)]
    [InlineData(6, 6.5, true, true)]
    public void Automatic_lounge_preserves_the_route_to_the_media_unit(double width, double length, bool table, bool pair)
    {
        var items = Automatic(RoomType.LivingRoom, width, length);
        Assert.Equal(table, items.Any(i => i.Label == "coffee table"));
        Assert.Equal(pair, items.Count(i => i.Shape == ItemShape.Sofa && i.Width >= 140) == 2);
    }

    private IReadOnlyList<PlanItem> Automatic(RoomType type, double width, double length)
    {
        Assert.True(PhotoPalette.TryRead("#112233,#445566,#778899,#ABCDEF", out var colors));

        return StarterLayout.For(type, width, length, 2.7, _catalog.ForRoom(type), colors);
    }

    [Theory]
    [InlineData(RoomType.LivingRoom, "three-seat sofa", "coffee table", "TV stand")]
    [InlineData(RoomType.Bedroom, "double bed", "nightstand", "wardrobe")]
    [InlineData(RoomType.Kitchen, "fridge", "cooker", "sink base cabinet with a sink and tap")]
    [InlineData(RoomType.Bathroom, "toilet", "vanity unit", "mirror cabinet")]
    [InlineData(RoomType.DiningRoom, "dining table", "dining chair", "sideboard")]
    [InlineData(RoomType.HomeOffice, "desk", "black mesh office chair with armrests", "bookshelf")]
    [InlineData(RoomType.KidsRoom, "single bed", "toy chest", "desk")]
    [InlineData(RoomType.Hallway, "shoe cabinet", "entryway bench", "coat hook rail")]
    [InlineData(RoomType.Laundry, "washing machine", "utility base cabinet with a deep sink and tap", "pull-down wall drying rack")]
    [InlineData(RoomType.WalkInCloset, "open shelving with a hanging rail", "shoe shelving", "dressing table")]
    public void Standard_room_has_styled_essentials(RoomType type, string first, string second, string third)
    {
        var catalog = _catalog.ForRoom(type);
        var items = StarterLayout.For(type, 4, 5, 2.6, catalog);

        foreach (var label in new[] { first, second, third })
        {
            Assert.True(items.Any(i => i.Label == label && i.Style is not null),
                $"{type} missing styled {label}. Placed: {string.Join(", ", items.Select(i => i.Label))}");
        }

        foreach (var item in items.Where(i => i.Style is not null))
        {
            var product = catalog.FirstOrDefault(o => o.Label == item.Label);

            if (product?.Materials is { Count: > 0 } materials)
            {
                Assert.Contains(item.Material, materials);
            }
        }
    }

    [Fact]
    public void Oslo_seating_and_appliances_fit_their_separate_footprints()
    {
        var living = StarterLayout.For(RoomType.LivingRoom, 4.4, 5.4, 2.7, _catalog.ForRoom(RoomType.LivingRoom));
        var kitchen = StarterLayout.For(RoomType.Kitchen, 4.8, 4.3, 2.7, _catalog.ForRoom(RoomType.Kitchen));
        var laundry = StarterLayout.For(RoomType.Laundry, 4.1, 1.8, 2.6, _catalog.ForRoom(RoomType.Laundry));

        Assert.Contains(living, i => i.Shape == ItemShape.Sofa && i.Rotation == 270);
        Assert.Contains(living, i => i.Shape == ItemShape.Sofa && i.Rotation == 0);
        var rug = Assert.Single(living, i => i.Shape == ItemShape.Rug);

        Assert.All(living.Where(i => i.Shape == ItemShape.Sofa), sofa =>
            Assert.True((sofa.Rotation == 0 ? rug.Y - rug.Depth / 2 : rug.X - rug.Width / 2) < sofa.Depth));
        Assert.DoesNotContain(laundry, i => i.Decorations.Names.Contains("utensil holder"));
        Assert.Contains(kitchen, i => i.Label == "kitchen island" && i.Width == 260);
        Assert.Equal(3, kitchen.Count(i => i.Label == "bar stool"));
        Assert.Contains(laundry, i => i.Label == "washing machine");
        Assert.Contains(laundry, i => i.Label == "tumble dryer");
        Assert.Contains(laundry, i => i.Label.StartsWith("utility base cabinet", StringComparison.Ordinal));
    }

    [Fact]
    public void Laundry_leaves_the_machine_and_sink_fronts_accessible()
    {
        var items = StarterLayout.For(RoomType.Laundry, 4, 5, 2.6, _catalog.ForRoom(RoomType.Laundry));

        Assert.Contains(items, i => i.Label == "tumble dryer");
        Assert.DoesNotContain(items, i => i.Wall is null && i.Rotation == 90 && i.Y - i.Width / 2 < 150);
        Assert.DoesNotContain(items, i => i.Wall is null && i.Rotation == 270 && i.Y - i.Width / 2 < 150);
    }

    [Fact]
    public void Kitchen_seating_faces_the_island_and_small_closets_keep_the_aisle_open()
    {
        var kitchen = StarterLayout.For(RoomType.Kitchen, 4, 5, 2.6, _catalog.ForRoom(RoomType.Kitchen));
        var seats = kitchen.Where(i => i.Label == "bar stool").ToList();
        var closet = StarterLayout.For(RoomType.WalkInCloset, 3, 3, 2.6, _catalog.ForRoom(RoomType.WalkInCloset));

        Assert.Equal(3, seats.Count);
        Assert.All(seats, seat => Assert.Equal(180, seat.Rotation));
        Assert.DoesNotContain(closet, i => i.Label == "dressing island with drawers");
    }
}
