using DesignApp.Application.Objects;

namespace DesignApp.Application.Interfaces;

/// <summary>Reads a product's photo into the details of the upload form: its name, category, shape, size, color and material.</summary>
public interface IProductDescriber
{
    /// <summary>Looks at the cropped photo of one product and suggests its details.</summary>
    /// <param name="image">The cropped photo, prepared for analysis.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The suggestion, or a failure the user can read.</returns>
    Task<Result<ProductSuggestion>> DescribeAsync(AnalysisImage image, CancellationToken cancellationToken);
}
