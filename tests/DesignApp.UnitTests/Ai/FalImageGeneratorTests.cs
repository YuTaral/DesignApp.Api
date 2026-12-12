using System.Net;
using System.Text.Json;
using DesignApp.Application.Objects;
using DesignApp.Infrastructure.Ai;
using DesignApp.Infrastructure.Ai.Fal;
using Microsoft.Extensions.Logging.Abstractions;

using Defaults = DesignApp.Infrastructure.Constants.Ai.Defaults;

namespace DesignApp.UnitTests.Ai;

/// <summary>Verifies the fal request schemas for GPT stills and FLUX panoramas.</summary>
public class FalImageGeneratorTests
{
    [Fact]
    public async Task FlareStillUsesMediumQualityAndOrdersTheGuideBeforeTheReference()
    {
        using var handler = new CaptureSubmission();
        using var client = new HttpClient(handler);
        var generator = new FalImageGenerator(client, new Settings(Defaults.ImageEndpoint), NullLogger<FalImageGenerator>.Instance);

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
    public async Task PanoramaUsesTheKleinLayoutSchemaWhenFlareIsConfigured()
    {
        using var handler = new CaptureSubmission();
        using var client = new HttpClient(handler);
        var generator = new FalImageGenerator(client, new Settings(Defaults.ImageEndpoint), NullLogger<FalImageGenerator>.Instance);

        await generator.GenerateAsync([1], null, "Panorama prompt", 7, [], new PhotoSize(2048, 1024), CancellationToken.None);

        Assert.Equal(Defaults.KleinImageEndpoint, handler.Endpoint);
        using var json = JsonDocument.Parse(handler.Body!);
        var request = json.RootElement;
        Assert.Equal(2048, request.GetProperty("image_size").GetProperty("width").GetInt32());
        Assert.Equal(7, request.GetProperty("seed").GetInt32());
        Assert.Equal(JsonValueKind.Array, request.GetProperty("bounding_boxes").ValueKind);
        Assert.False(request.TryGetProperty("quality", out _));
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
