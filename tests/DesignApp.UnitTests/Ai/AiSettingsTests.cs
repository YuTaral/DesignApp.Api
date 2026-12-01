using DesignApp.Infrastructure.Ai;

namespace DesignApp.UnitTests.Ai;

/// <summary>The stored AI settings: hand-edited values are checked.</summary>
public class AiSettingsTests
{
    [Fact]
    public void The_defaults_can_be_used()
    {
        Assert.Empty(new AiSettings().Problems());
    }

    [Theory]
    [InlineData("fal.run/flux")]
    [InlineData("http://queue.fal.run/flux")]
    [InlineData(" ")]
    public void An_image_endpoint_that_is_not_https_is_named(string endpoint)
    {
        var problems = new AiSettings { ImageEndpoint = endpoint }.Problems();

        Assert.Contains(nameof(AiSettings.ImageEndpoint), Assert.Single(problems), StringComparison.Ordinal);
    }
}
