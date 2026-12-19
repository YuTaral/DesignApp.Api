using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using Microsoft.Extensions.Configuration;

namespace DesignApp.Infrastructure.Photos;

/// <summary>Submits the room once to the private GPU endpoint. Credentials stay on the API.</summary>
internal sealed class RunpodPanoramaRenderer(HttpClient http, IConfiguration config) : IRoomPanoramaRenderer
{
    private const string Failed = "The 360° render could not finish. Please try again.";
    private sealed record Job(string Id, string Status, Picture? Output);
    private sealed record Picture(byte[] Photo);

    /// <inheritdoc/>
    public async Task<Result<byte[]>> RenderAsync(byte[] scene, CancellationToken cancellationToken)
    {
        var endpoint = config["Runpod:EndpointId"];
        var token = config["Runpod:ApiKey"];

        if (string.IsNullOrWhiteSpace(endpoint) || !endpoint.All(char.IsAsciiLetterOrDigit) || string.IsNullOrWhiteSpace(token))
        {
            return Result.Failure<byte[]>("The 360° renderer has not been configured.");
        }

        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var url = $"https://api.runpod.ai/v2/{endpoint}";
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(TimeSpan.FromMinutes(10));

        try
        {
            using var submitted = await http.PostAsJsonAsync($"{url}/run",
                new { input = new { scene }, policy = new { executionTimeout = 300000, ttl = 600000 } }, limit.Token);
            submitted.EnsureSuccessStatusCode();
            var job = await submitted.Content.ReadFromJsonAsync<Job>(limit.Token);
            var id = job?.Id;

            while (job?.Status is "IN_QUEUE" or "IN_PROGRESS")
            {
                await Task.Delay(TimeSpan.FromSeconds(2), limit.Token);
                job = await http.GetFromJsonAsync<Job>($"{url}/status/{Uri.EscapeDataString(id!)}", limit.Token);
            }

            return job is { Status: "COMPLETED", Output.Photo.Length: > 0 }
                ? Result.Success(job.Output.Photo) : Result.Failure<byte[]>(Failed);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException || ex is OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            return Result.Failure<byte[]>(Failed);
        }
    }
}
