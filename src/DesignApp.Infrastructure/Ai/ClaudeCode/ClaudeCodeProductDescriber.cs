using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Infrastructure.Ai.Claude;
using Microsoft.Extensions.Logging;

using P = DesignApp.Infrastructure.Constants.Ai.RoomBuilder.ProductPhoto;

namespace DesignApp.Infrastructure.Ai.ClaudeCode;

/// <summary>Reads a product's photo into the upload form's details through Claude Code, in Development only: the same instructions and schema as <see cref="ClaudeProductDescriber"/>.</summary>
/// <param name="asker">Asks Claude Code.</param>
/// <param name="logger">Records why Claude Code gave no answer (an expired login, for one).</param>
internal sealed partial class ClaudeCodeProductDescriber(ClaudeCodeAsker asker, ILogger<ClaudeCodeProductDescriber> logger) : IProductDescriber
{
    /// <inheritdoc/>
    public async Task<Result<ProductSuggestion>> DescribeAsync(AnalysisImage image, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(image);
        var message = ClaudeCodeWire.Message(image, P.Message);

        try
        {
            var answer = await asker.AskAsync(P.Model, P.System, message, ProductPhotoJson.Schema(), "read a product photo", cancellationToken);

            return ProductPhotoJson.Parse(answer);
        }
        catch (InvalidOperationException failure)
        {
            // A suggestion is optional: the form can be filled in by hand, so the user gets a readable failure, not a server error.
            LogFailed(failure.Message);

            return Result.Failure<ProductSuggestion>(Application.Constants.Messages.ProductSuggestFailed);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Claude Code gave no suggestion for a product photo: {Reason}")]
    private partial void LogFailed(string reason);
}
