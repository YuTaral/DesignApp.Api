using DesignApp.Domain.Objects;
using DesignApp.Infrastructure.Photos;
using SkiaSharp;

using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests.Builder;

/// <summary>Protect unselected objects and check the shape of the corrected edge in perspective.</summary>
public sealed class SphereEdgesTests
{
    [Fact]
    public void Only_the_selected_long_edge_moves_towards_a_great_circle()
    {
        using var photo = new SKBitmap(3840, 1920, SKColorType.Rgba8888, SKAlphaType.Opaque);
        using var mask = photo.Copy();
        photo.Erase(SKColors.White);
        photo.Erase(SKColors.Black, new SKRectI(0, 1100, 3840, 1920));
        mask.Erase(SKColors.Black);
        mask.Erase(new SKColor(1, 0, 0), new SKRectI(1600, 1080, 2100, 1400));
        var before = photo.Bytes;

        SphereEdges.Apply(photo, mask, [2]);
        Assert.True(before.AsSpan().SequenceEqual(photo.GetPixelSpan()));

        SphereEdges.Apply(photo, mask, [1]);
        Assert.True(photo.GetPixel(1850, 1100).Red > 128);
        Assert.True(photo.GetPixel(1610, 1099).Red < 128);
        Assert.Equal(SKColors.White, photo.GetPixel(800, 1099));
        Assert.Equal(SKColors.Black, photo.GetPixel(800, 1100));
    }

    [Theory]
    [InlineData("round table", ItemShape.Table, false)]
    [InlineData("upholstered bench", ItemShape.Box, false)]
    [InlineData("sofa", ItemShape.Sofa, false)]
    [InlineData("dining table", ItemShape.Table, true)]
    public void Restricts_correction_to_hard_straight_products(string name, ItemShape shape, bool eligible)
    {
        var item = new PlanItem(name, shape, 200, 80, 120, 80, 75, 0, HexColor.Parse("#333333"));

        Assert.Equal(eligible, SphereEdges.Eligible(item));
    }
}
