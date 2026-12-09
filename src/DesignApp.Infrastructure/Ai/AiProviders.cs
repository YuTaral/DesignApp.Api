using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Infrastructure.Ai.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using static DesignApp.Domain.Constants;

namespace DesignApp.Infrastructure.Ai;

/// <summary>
/// Hands out the fake or the real providers per room. The fakes always exist; the real ones only
/// when both keys are set, and are created the first time a room asks for them.
/// </summary>
/// <param name="services">Resolves the providers.</param>
/// <param name="options">The AI settings.</param>
internal sealed class AiProviders(IServiceProvider services, IOptions<AiOptions> options) : IAiProviders
{
    /// <inheritdoc/>
    public AiAvailability Availability { get; } = new(
        options.Value.UseFakes ? AiMode.Fake : AiMode.Real,
        options.Value.AllowAiSwitch,
        options.Value.HasRealKeys);

    /// <inheritdoc/>
    public IRoomBuilderAi Builder(AiMode mode)
    {
        return mode is AiMode.Fake
            ? services.GetRequiredService<FakeRoomBuilderAi>()
            : services.GetKeyedService<IRoomBuilderAi>(Constants.Ai.RealKey) ?? throw NotSetUp();
    }

    /// <inheritdoc/>
    public IPhotoPlanner PhotoPlanner(AiMode mode)
    {
        return mode is AiMode.Fake
            ? services.GetRequiredService<FakePhotoPlanner>()
            : services.GetKeyedService<IPhotoPlanner>(Constants.Ai.RealKey) ?? throw NotSetUp();
    }

    /// <inheritdoc/>
    public IProductDescriber ProductDescriber(AiMode mode)
    {
        return mode is AiMode.Fake
            ? services.GetRequiredService<FakeProductDescriber>()
            : services.GetKeyedService<IProductDescriber>(Constants.Ai.RealKey) ?? throw NotSetUp();
    }

    /// <inheritdoc/>
    public IImageGenerator Images(AiMode mode)
    {
        return mode is AiMode.Fake
            ? services.GetRequiredService<FakeImageGenerator>()
            : services.GetKeyedService<IImageGenerator>(Constants.Ai.RealKey) ?? throw NotSetUp();
    }

    /// <summary>The error for the real AI without keys (choosing it is refused before this can happen).</summary>
    private static InvalidOperationException NotSetUp()
    {
        return new(Constants.Config.RealAiNotSetUp);
    }
}
