using DesignApp.Infrastructure.Palettes;

namespace DesignApp.UnitTests.Rooms;

/// <summary>The embedded paint palettes the builder's color choices offer.</summary>
public class PaletteTests
{
    private static readonly EmbeddedPaletteCatalog Catalog = new();

    [Fact]
    public void RAL_Classic_is_embedded_with_about_two_hundred_paints()
    {
        var ral = Assert.Single(Catalog.Palettes, p => p.Id == "ral-classic");

        Assert.Equal("RAL Classic", ral.Name);
        Assert.InRange(ral.Paints.Count, 200, 230);
        Assert.Equal(ral.Paints.Count, ral.Paints.Select(p => p.Id).Distinct().Count());
        Assert.All(ral.Paints, p => Assert.StartsWith("RAL ", p.Code));
        Assert.All(ral.Paints, p => Assert.False(string.IsNullOrWhiteSpace(p.Name)));
        Assert.NotEmpty(ral.Notice);
    }

    [Fact]
    public void A_paint_is_found_by_its_reference()
    {
        var white = Catalog.Find("ral-classic/9010");

        Assert.NotNull(white);
        Assert.Equal(("RAL 9010", "Pure white"), (white.Code, white.Name));
        Assert.Null(Catalog.Find("ral-classic/0000"));
        Assert.Null(Catalog.Find("brand/9010"));
    }
}
