using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.UnitTests;

/// <summary>The same providers for every AI mode, so a test decides what "the AI" does.</summary>
/// <param name="builder">The room builder's language model; none unless a test needs it.</param>
/// <param name="images">The room builder's image model; none unless a test needs it.</param>
/// <param name="photoPlanner">What reads a room photo into a plan; none unless a test needs it.</param>
/// <param name="productDescriber">What reads a product photo into form details; none unless a test needs it.</param>
internal sealed class FixedAiProviders(
    IRoomBuilderAi? builder = null, IImageGenerator? images = null, IPhotoPlanner? photoPlanner = null, IProductDescriber? productDescriber = null)
    : IAiProviders
{
    /// <inheritdoc/>
    public AiAvailability Availability { get; } = new(AiMode.Fake, CanChoose: true, RealAvailable: true);

    /// <summary>The modes rooms asked for, in order.</summary>
    public List<AiMode> Asked { get; } = [];

    public IRoomBuilderAi Builder(AiMode mode)
    {
        Asked.Add(mode);

        return builder ?? throw new InvalidOperationException("This test has no room builder AI.");
    }

    /// <inheritdoc/>
    public IPhotoPlanner PhotoPlanner(AiMode mode)
    {
        Asked.Add(mode);

        return photoPlanner ?? throw new InvalidOperationException("This test has no photo planner.");
    }

    /// <inheritdoc/>
    public IProductDescriber ProductDescriber(AiMode mode)
    {
        Asked.Add(mode);

        return productDescriber ?? throw new InvalidOperationException("This test has no product describer.");
    }

    public IImageGenerator Images(AiMode mode)
    {
        return images ?? throw new InvalidOperationException("This test has no image generator.");
    }
}
