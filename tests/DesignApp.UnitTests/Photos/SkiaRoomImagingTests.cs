using DesignApp.Infrastructure.Photos;
using DesignApp.Tests;

namespace DesignApp.UnitTests.Photos;

/// <summary>Scaling photos for the AI that reads them into a plan.</summary>
public class SkiaRoomImagingTests
{
    private readonly SkiaRoomImaging _imaging = new();

    [Fact]
    public void Large_photos_are_scaled_down_for_the_ai()
    {
        var image = _imaging.PrepareForAnalysis(new MemoryStream(TestImages.Create(4096, 2048)));

        Assert.Equal((DesignApp.Application.Constants.Analysis.MaxLongEdge, DesignApp.Application.Constants.Analysis.MaxLongEdge / 2), (image.Width, image.Height));
        using var decoded = TestImages.Decode(image.Jpeg);

        Assert.Equal((image.Width, image.Height), (decoded.Width, decoded.Height));
    }

    [Fact]
    public void Small_photos_are_used_as_they_are()
    {
        var jpeg = TestImages.Create(800, 600);

        var image = _imaging.PrepareForAnalysis(new MemoryStream(jpeg));

        Assert.Equal((800, 600), (image.Width, image.Height));
        Assert.Equal(jpeg, image.Jpeg);
    }
}
