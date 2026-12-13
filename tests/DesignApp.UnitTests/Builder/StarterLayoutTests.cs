using DesignApp.Application.Helpers;
using DesignApp.Infrastructure.Builder;

using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Builder;

/// <summary>New furnished plans use editable product presets and keep their functional groups together.</summary>
public class StarterLayoutTests
{
    private readonly EmbeddedObjectCatalog _catalog = new();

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
