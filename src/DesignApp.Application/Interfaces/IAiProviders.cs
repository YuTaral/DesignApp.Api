using DesignApp.Application.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Interfaces;

/// <summary>Hands out the AI providers of a mode: the fakes, or Claude and FLUX on fal.ai.</summary>
public interface IAiProviders
{
    /// <summary>Which modes can be used.</summary>
    AiAvailability Availability { get; }

    /// <summary>The room builder's language model of a mode: the fake or Claude Haiku.</summary>
    /// <param name="mode">The plan's AI mode.</param>
    /// <exception cref="InvalidOperationException">The mode isn't set up.</exception>
    IRoomBuilderAi Builder(AiMode mode);

    /// <summary>What reads a room photo into a plan, of a mode: the fake or Claude.</summary>
    /// <param name="mode">The uploaded room's AI mode.</param>
    /// <exception cref="InvalidOperationException">The mode isn't set up.</exception>
    IPhotoPlanner PhotoPlanner(AiMode mode);

    /// <summary>What reads a product's photo into the upload form's details, of a mode: the fake or Claude.</summary>
    /// <param name="mode">The plan's AI mode.</param>
    /// <exception cref="InvalidOperationException">The mode isn't set up.</exception>
    IProductDescriber ProductDescriber(AiMode mode);

    /// <summary>The image model that turns a built room's 3D view into a photo: the fake or one on fal.ai.</summary>
    /// <param name="mode">The plan's AI mode.</param>
    /// <exception cref="InvalidOperationException">The mode isn't set up.</exception>
    IImageGenerator Images(AiMode mode);
}
