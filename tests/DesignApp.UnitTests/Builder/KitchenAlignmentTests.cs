using DesignApp.Application.Objects;
using DesignApp.Infrastructure.Photos;
using SkiaSharp;

namespace DesignApp.UnitTests.Builder;

/// <summary>Checks that alignment moves a measurable island and rejects ambiguous images.</summary>
public class KitchenAlignmentTests
{
    [Fact]
    public void Registers_the_island_and_keeps_its_color()
    {
        var alignment = new SkiaKitchenPhotoAlignment();
        var guide = Kitchen(170, 342);
        var photo = Kitchen(146, 366, verticalMarker: true);

        var aligned = alignment.Align(photo, guide, new ItemBox(0, 170d / 512, 165d / 384, 342d / 512, 235d / 384), CancellationToken.None);

        Assert.NotNull(aligned);
        using var bitmap = SKBitmap.Decode(aligned);
        Assert.Equal(new SKColor(123, 149, 112), bitmap.GetPixel(255, 197));
        Assert.NotEqual(new SKColor(123, 149, 112), bitmap.GetPixel(155, 197));
        var ceilingMarker = Enumerable.Range(20, 45).Where(x => bitmap.GetPixel(x, 40).Red < 50);
        var wallMarker = Enumerable.Range(20, 45).Where(x => bitmap.GetPixel(x, 150).Red < 50);
        Assert.NotEmpty(ceilingMarker);
        Assert.Equal(ceilingMarker, wallMarker);
    }

    [Fact]
    public void No_edges_means_no_second_pass()
    {
        using var bitmap = new SKBitmap(512, 384);
        bitmap.Erase(SKColors.White);
        using var image = SKImage.FromBitmap(bitmap);
        using var flat = image.Encode(SKEncodedImageFormat.Png, 100);
        var alignment = new SkiaKitchenPhotoAlignment();

        var result = alignment.Align(flat.ToArray(), Kitchen(170, 342), new ItemBox(0, .33, .43, .67, .61), CancellationToken.None);

        Assert.Null(result);
    }

    internal static byte[] Kitchen(int left, int right, bool verticalMarker = false)
    {
        using var bitmap = new SKBitmap(512, 384);
        using var canvas = new SKCanvas(bitmap);
        using var paint = new SKPaint { Color = new SKColor(210, 204, 190) };
        using var outline = new SKPathBuilder();
        canvas.Clear(new SKColor(164, 154, 142));
        canvas.DrawRect(128, 84, 256, 113, paint);
        outline.MoveTo(0, 0);
        outline.LineTo(512, 0);
        outline.LineTo(512, 28);
        outline.LineTo(384, 84);
        outline.LineTo(128, 84);
        outline.LineTo(0, 28);
        outline.Close();
        paint.Color = SKColors.White;
        using var ceiling = outline.Detach();
        canvas.DrawPath(ceiling, paint);
        canvas.DrawRect(0, 235, 512, 149, paint);
        paint.Color = new SKColor(123, 149, 112);
        canvas.DrawRect(left, 170, right - left, 65, paint);
        paint.Color = new SKColor(189, 147, 90);
        canvas.DrawRect(left, 165, right - left, 5, paint);
        if (verticalMarker)
        {
            paint.Color = SKColors.Black;
            canvas.DrawRect(38, 0, 7, 235, paint);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);

        return encoded.ToArray();
    }
}
