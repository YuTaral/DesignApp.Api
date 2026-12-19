using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DesignApp.Infrastructure.Photos;
using Microsoft.Extensions.Configuration;

namespace DesignApp.UnitTests.Builder;

/// <summary>Verifies the app-to-worker HTTP contract without charging for another render.</summary>
public class RunpodPanoramaTests
{
    private static readonly string[] ExpectedPaths = ["/v2/room/run", "/v2/room/status/render"];

    private sealed class Endpoint : HttpMessageHandler
    {
        public List<string> Paths { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Paths.Add(request.RequestUri!.AbsolutePath);
            Assert.Equal("Bearer", request.Headers.Authorization?.Scheme);

            if (request.Method == HttpMethod.Post)
            {
                var job = await request.Content!.ReadFromJsonAsync<JsonElement>(cancellationToken);
                Assert.Equal(new byte[] { 1, 2 }, job.GetProperty("input").GetProperty("scene").GetBytesFromBase64());
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new { id = "render", status = "IN_QUEUE" }) };
            }

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new { id = "render", status = "COMPLETED", output = new { photo = new byte[] { 3, 4 } } }),
            };
        }
    }

    [Fact]
    public async Task Submits_once_and_reads_the_finished_photo_from_the_same_job()
    {
        using var endpoint = new Endpoint();
        using var http = new HttpClient(endpoint);
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Runpod:EndpointId"] = "room", ["Runpod:ApiKey"] = "test",
        }).Build();
        var result = await new RunpodPanoramaRenderer(http, config).RenderAsync([1, 2], CancellationToken.None);

        Assert.Equal(new byte[] { 3, 4 }, result.Value);
        Assert.Equal(ExpectedPaths, endpoint.Paths);
    }
}
