using System.Net;
using System.Text.Json;
using DesignApp.Application.Objects;
using DesignApp.Infrastructure.Ai;
using DesignApp.Infrastructure.Ai.Fal;
using Microsoft.Extensions.Logging.Abstractions;

using Defaults = DesignApp.Infrastructure.Constants.Ai.Defaults;

namespace DesignApp.UnitTests.Ai;

/// <summary>Verifies the fal request schemas for GPT Flare (the default) and FLUX.</summary>
public sealed class FalImageGeneratorTests : IDisposable
{
    private readonly CaptureSubmission handler = new();
    private readonly HttpClient client;
    private readonly FalImageGenerator generator;

    /// <summary>Each test receives its own isolated submission capture.</summary>
    public FalImageGeneratorTests()
    {
        client = new HttpClient(handler);
        generator = new FalImageGenerator(client, new Settings(Defaults.ImageEndpoint), NullLogger<FalImageGenerator>.Instance);
    }

    public void Dispose() => client.Dispose();

    [Fact]
    public async Task FlareSphereOverridesTheStillEndpointWithoutSendingFluxBoxes()
    {
        var adapter = new FalImageGenerator(client, new Settings(Defaults.PanoramaEndpoint), NullLogger<FalImageGenerator>.Instance);
        var size = new PanoramaSettings(true).NativeSize();

        await adapter.GenerateAsync([1], [2], "Sphere", null, null, size, CancellationToken.None);

        using var json = JsonDocument.Parse(handler.Body!);
        var request = json.RootElement;
        Assert.Equal(Defaults.GptFlareImageEndpoint, handler.Endpoint);
        Assert.Equal("Sphere", request.GetProperty("prompt").GetString());
        Assert.Equal(2, request.GetProperty("image_urls").GetArrayLength());
        Assert.Equal("medium", request.GetProperty("quality").GetString());
        Assert.Equal(3840, request.GetProperty("image_size").GetProperty("width").GetInt32());
        Assert.False(request.TryGetProperty("bounding_boxes", out _));
    }

    [Fact]
    public async Task AutomaticSphereOverridesOnlyThePanoramaEndpoint()
    {
        var size = new PhotoSize(4096, 2048) { AutomaticPanorama = new(false) };
        var box = new LayoutBox("object1", "empty desk", 0.2, 0.3, 0.4, 0.5);

        await generator.GenerateAsync([1], null, "Sphere", null, [box], size, CancellationToken.None);

        using var json = JsonDocument.Parse(handler.Body!);
        var request = json.RootElement;

        Assert.Equal(Defaults.PanoramaEndpoint, handler.Endpoint);
        Assert.Equal(4096, request.GetProperty("image_size").GetProperty("width").GetInt32());
        Assert.Equal(2048, request.GetProperty("image_size").GetProperty("height").GetInt32());
        Assert.Equal("empty desk", request.GetProperty("bounding_boxes")[0].GetProperty("description").GetString());
        Assert.False(request.GetProperty("enable_prompt_expansion").GetBoolean());
    }

    [Fact]
    public async Task FlareStillUsesMediumQualityAndOrdersTheGuideBeforeTheReference()
    {
        await generator.GenerateAsync([1], [0xff, 0xd8], "Photo prompt", 7, [], null, CancellationToken.None);

        Assert.Equal(Defaults.GptFlareImageEndpoint, handler.Endpoint);
        using var json = JsonDocument.Parse(handler.Body!);
        var request = json.RootElement;
        Assert.Equal("medium", request.GetProperty("quality").GetString());
        Assert.Equal("jpeg", request.GetProperty("output_format").GetString());
        Assert.Equal(1024, request.GetProperty("image_size").GetProperty("width").GetInt32());
        Assert.Equal(768, request.GetProperty("image_size").GetProperty("height").GetInt32());
        Assert.StartsWith("data:image/png;base64,", request.GetProperty("image_urls")[0].GetString());
        Assert.StartsWith("data:image/jpeg;base64,", request.GetProperty("image_urls")[1].GetString());
        Assert.Contains("Use the first image as the fixed camera frame", request.GetProperty("prompt").GetString());
        Assert.False(request.TryGetProperty("seed", out _));
        Assert.False(request.TryGetProperty("bounding_boxes", out _));
        Assert.False(request.TryGetProperty("enable_prompt_expansion", out _));
    }

    [Fact]
    public async Task PanoramaUsesFlareWithinItsSizeLimits()
    {
        await generator.GenerateAsync([1], null, "Panorama prompt", 7, [], new PhotoSize(4096, 2048), CancellationToken.None);

        Assert.Equal(Defaults.GptFlareImageEndpoint, handler.Endpoint);
        using var json = JsonDocument.Parse(handler.Body!);
        var request = json.RootElement;
        Assert.Equal(3840, request.GetProperty("image_size").GetProperty("width").GetInt32());
        Assert.Equal(1920, request.GetProperty("image_size").GetProperty("height").GetInt32());
        Assert.Equal("medium", request.GetProperty("quality").GetString());
        Assert.False(request.TryGetProperty("bounding_boxes", out _));
    }

    [Fact]
    public async Task ASmallRedesignIsScaledUpToFlaresFewestPixels()
    {
        await generator.GenerateAsync([1], null, "Redesign prompt", null, null, new PhotoSize(656, 464), CancellationToken.None);

        using var json = JsonDocument.Parse(handler.Body!);
        var size = json.RootElement.GetProperty("image_size");
        Assert.True(size.GetProperty("width").GetInt32() * size.GetProperty("height").GetInt32() >= 655_360);
    }

    /// <summary>Stops before queue polling and captures the actual JSON submitted by the adapter.</summary>
    private sealed class CaptureSubmission : HttpMessageHandler
    {
        public string? Endpoint { get; private set; }
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Endpoint = request.RequestUri?.AbsoluteUri;
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(HttpStatusCode.BadRequest);
        }
    }

    private sealed class Settings(string endpoint) : IAiSettingsStore
    {
        public Task<AiSettings> GetAsync(CancellationToken cancellationToken) => Task.FromResult(new AiSettings { ImageEndpoint = endpoint });
    }
}
