using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Domain.Objects;
using Microsoft.Extensions.Options;

using static DesignApp.Domain.Constants;
using P = DesignApp.Infrastructure.Constants.Ai.RoomBuilder.ProductPhoto.Fake;

namespace DesignApp.Infrastructure.Ai.Fakes;

/// <summary>The free stand-in for reading a product's photo: the same walnut sideboard for every photo.</summary>
/// <param name="options">The fake step delay.</param>
internal sealed class FakeProductDescriber(IOptions<AiOptions> options) : IProductDescriber
{
    /// <inheritdoc/>
    public async Task<Result<ProductSuggestion>> DescribeAsync(AnalysisImage image, CancellationToken cancellationToken)
    {
        await Task.Delay(options.Value.FakeStepDelay, cancellationToken);

        return new ProductSuggestion(P.Name, ProductCategory.Storage, ItemShape.Box, 160, 45, 80, HexColor.Parse(P.Color), P.Material);
    }
}
