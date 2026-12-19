using DesignApp.Application.Objects;

using C = DesignApp.Application.Constants.Panoramas;

namespace DesignApp.UnitTests.Builder;

/// <summary>Checks full-turn headings, tilt and zoom for saved photos.</summary>
public class PanoramaViewTests
{
    [Theory]
    [InlineData(23)]
    [InlineData(35)]
    [InlineData(60)]
    [InlineData(75)]
    [InlineData(90)]
    public void Rear_headings_are_available_at_every_valid_tilt(double fov)
    {
        foreach (var pitch in new[] { -PanoramaView.MaxTilt(fov), 0, PanoramaView.MaxTilt(fov) })
        {
            Assert.True(new PanoramaView(-180, pitch, fov).IsAllowed);
            Assert.True(new PanoramaView(180, pitch, fov).IsAllowed);
            Assert.False(new PanoramaView(181, pitch, fov).IsAllowed);
        }
    }

    [Fact]
    public void Tilt_and_zoom_stay_inside_the_viewer_range()
    {
        // The viewer's start (a little down) and the first saved view are allowed.
        Assert.True(new PanoramaView(120, -6, 75).IsAllowed);
        Assert.True(new PanoramaView(120, C.FrontPitch, C.FrontFov).IsAllowed);
        // Straight up or down stays out of view: a 75-degree lens tilts at most 48.5 degrees, a 35-degree one 68.5.
        Assert.Equal(48.5, PanoramaView.MaxTilt(75), 3);
        Assert.Equal(68.5, PanoramaView.MaxTilt(35), 3);
        Assert.False(new PanoramaView(0, 60, 75).IsAllowed);
        Assert.False(new PanoramaView(0, -80, 35).IsAllowed);
        // The narrowest lens is the most zoomed in the viewer goes.
        Assert.True(new PanoramaView(0, 0, 23).IsAllowed);
        Assert.False(new PanoramaView(0, 0, 22).IsAllowed);
    }
}
