using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;

namespace DesignApp.Application.UseCases;

/// <summary>Use case: let the AI of a plan read the cropped photo of a product into suggested details for the upload form. Nothing is saved.</summary>
/// <param name="photoProcessor">Validates and normalizes the image.</param>
/// <param name="plans">Where plans are stored (the plan says which AI to use).</param>
/// <param name="currentUser">Who asks: only signed-in users, as a real call costs money.</param>
/// <param name="ai">The AI providers.</param>
public sealed class SuggestProductDetails(IPhotoProcessor photoProcessor, IPlanRepository plans, ICurrentUser currentUser, IAiProviders ai)
{
    /// <summary>Suggests the details of the product in a photo.</summary>
    /// <param name="planId">The plan being built; its AI mode (fake or real) decides who reads the photo.</param>
    /// <param name="image">The cropped photo's bytes.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    /// <returns>The suggestion, a failure the user can read, or <c>null</c> when the user has no such plan.</returns>
    public async Task<Result<ProductSuggestion>?> HandleAsync(Guid planId, Stream image, CancellationToken cancellationToken)
    {
        if (!currentUser.IsSignedIn)
        {
            return Result.Failure<ProductSuggestion>(Constants.Messages.ProductSuggestSignIn);
        }

        var plan = await plans.FindAsync(planId, currentUser.Id, cancellationToken);

        if (plan is null)
        {
            return null;
        }

        var processed = photoProcessor.Process(image, Constants.Products.MinImageEdge);

        if (!processed.Succeeded)
        {
            return Result.Failure<ProductSuggestion>(processed.Error);
        }

        var photo = processed.Value;
        var suggestion = await ai.ProductDescriber(plan.AiMode).DescribeAsync(new AnalysisImage(photo.Content, photo.Width, photo.Height), cancellationToken);

        return suggestion;
    }
}
