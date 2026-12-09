using System.Diagnostics;
using Anthropic;
using Anthropic.Models.Messages;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using Microsoft.Extensions.Logging;

using P = DesignApp.Infrastructure.Constants.Ai.RoomBuilder.ProductPhoto;

namespace DesignApp.Infrastructure.Ai.Claude;

/// <summary>Reads a product's photo into the upload form's details on Claude Haiku (vision with a structured answer, see <see cref="ProductPhotoJson"/>).</summary>
/// <param name="client">The Anthropic client.</param>
/// <param name="logger">Records the tokens each call used.</param>
internal sealed partial class ClaudeProductDescriber(IAnthropicClient client, ILogger<ClaudeProductDescriber> logger) : IProductDescriber
{
    /// <inheritdoc/>
    public async Task<Result<ProductSuggestion>> DescribeAsync(AnalysisImage image, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(image);
        var started = Stopwatch.GetTimestamp();
        var photo = new ImageBlockParam { Source = new Base64ImageSource { Data = Convert.ToBase64String(image.Jpeg), MediaType = MediaType.ImageJpeg } };
        var text = new TextBlockParam { Text = P.Message };
        var response = await client.Messages.Create(new MessageCreateParams
        {
            Model = P.Model,
            MaxTokens = P.MaxTokens,
            System = P.System,
            OutputConfig = new OutputConfig { Format = new JsonOutputFormat { Schema = ProductPhotoJson.Schema() } },
            Messages = [new UserMessageParam { Content = new List<ContentBlockParam> { photo, text } }],
        }, cancellationToken);
        var seconds = Stopwatch.GetElapsedTime(started).TotalSeconds;

        LogUsage(P.Model, response.Usage.InputTokens, response.Usage.OutputTokens, seconds);

        return response.StopReason == StopReason.EndTurn
            ? ProductPhotoJson.Parse(ClaudeAnswer.Text(response))
            : Result.Failure<ProductSuggestion>(Application.Constants.Messages.ProductSuggestFailed);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Claude {Model} read a product photo with {InputTokens} input and {OutputTokens} output tokens in {Seconds:0.0} s")]
    private partial void LogUsage(string model, long inputTokens, long outputTokens, double seconds);
}
