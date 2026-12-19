using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Anthropic;
using DesignApp.Application.Interfaces;
using DesignApp.Infrastructure.Ai;
using DesignApp.Infrastructure.Ai.Claude;
using DesignApp.Infrastructure.Ai.ClaudeCode;
using DesignApp.Infrastructure.Ai.Fakes;
using DesignApp.Infrastructure.Ai.Fal;
using DesignApp.Infrastructure.Background;
using DesignApp.Infrastructure.Database;
using DesignApp.Infrastructure.Email;
using DesignApp.Infrastructure.FileStorage;
using DesignApp.Infrastructure.Identity;
using DesignApp.Infrastructure.Library;
using DesignApp.Infrastructure.Builder;
using DesignApp.Infrastructure.Palettes;
using DesignApp.Infrastructure.Photos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;

namespace DesignApp.Infrastructure;

/// <summary>Registers the Infrastructure layer: database, photo storage and photo processing.</summary>
public static class DependencyInjection
{
    /// <summary>Adds Postgres (EF Core), S3-compatible storage, SkiaSharp imaging and the AI pipeline.</summary>
    /// <param name="builder">The host builder; reads the <c>designapp</c> connection string and the <c>Storage</c> and <c>Ai</c> sections.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        // Aspire's integration adds connection retries, health checks and OpenTelemetry tracing.
        builder.AddNpgsqlDbContext<AppDbContext>(Constants.Config.DatabaseName,
            configureDbContextOptions: options => options.UseSnakeCaseNamingConvention());
        builder.Services.AddScoped<IRoomRepository, RoomRepository>();
        builder.Services.AddScoped<IDesignRepository, DesignRepository>();
        builder.Services.AddScoped<IGalleryRepository, GalleryRepository>();
        builder.Services.AddScoped<IBlogRepository, BlogRepository>();
        builder.Services.AddSingleton<ISystemLog, SystemLogRepository>();
        builder.Services.AddScoped<IPlanRepository, PlanRepository>();
        builder.Services.AddScoped<IFloorRepository, FloorRepository>();
        builder.Services.AddScoped<IProductRepository, ProductRepository>();
        builder.Services.AddSingleton<IObjectCatalog, EmbeddedObjectCatalog>();

        builder.Services.AddOptions<StorageOptions>()
            .Bind(builder.Configuration.GetSection(Constants.Config.StorageSection))
            .Validate(o => o.AccessKey.Length > 0 && o.SecretKey.Length > 0, Constants.Config.StorageKeysRequired)
            .ValidateOnStart();
        builder.Services.AddSingleton<IAmazonS3>(sp => CreateS3Client(sp.GetRequiredService<IOptions<StorageOptions>>().Value));
        builder.Services.AddSingleton<S3FileStorage>();
        builder.Services.AddSingleton<IFileStorage>(sp => sp.GetRequiredService<S3FileStorage>());

        builder.Services.AddSingleton<IPhotoProcessor, SkiaPhotoProcessor>();
#pragma warning disable EXTEXP0001
        builder.Services.AddHttpClient<IRoomPanoramaRenderer, RunpodPanoramaRenderer>().RemoveAllResilienceHandlers();
#pragma warning restore EXTEXP0001
        builder.Services.AddSingleton<IPanoramaImaging, SkiaPanoramaImaging>();
        builder.Services.AddSingleton<IPhotoColors, SkiaPhotoColors>();
        builder.Services.AddSingleton<IKitchenPhotoAlignment, SkiaKitchenPhotoAlignment>();
        builder.Services.AddSingleton<IProductCutout, SkiaProductCutout>();
        builder.Services.AddSingleton<IProductReferenceSheet, SkiaProductReferenceSheet>();
        builder.Services.AddSingleton<ILibrary, EmbeddedLibrary>();
        builder.Services.AddSingleton<IPaletteCatalog, EmbeddedPaletteCatalog>();

        builder.Services.AddOptions<EmailOptions>().Bind(builder.Configuration.GetSection(Constants.Config.EmailSection));
        builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
        builder.Services.AddOptions<GoogleOptions>().Bind(builder.Configuration.GetSection(Constants.Config.GoogleSection));
        builder.Services.AddHttpClient<IGoogleTokenVerifier, GoogleTokenVerifier>();

        AddAiPipeline(builder);

        return builder;
    }

    /// <summary>
    /// Adds the unsaved-upload cleanup and the AI providers. The fakes are always there; Claude and FLUX on fal.ai
    /// whenever they are set up (required unless <c>Ai:UseFakes</c> is on): FLUX needs the fal.ai key, Claude the
    /// Anthropic key or, in Development only, <c>Ai:UseClaudeSubscription</c> (Claude Code on the developer's PC). Each
    /// room or plan uses the mode it was made with.
    /// </summary>
    /// <param name="builder">The host builder.</param>
    private static void AddAiPipeline(IHostApplicationBuilder builder)
    {
        builder.Services.AddOptions<AiOptions>()
            .Bind(builder.Configuration.GetSection(Constants.Config.AiSection))
            .Validate(o => o.UseFakes || o.HasRealKeys, Constants.Config.AiKeysRequired)
            .Validate(o => !o.UseClaudeSubscription || builder.Environment.IsDevelopment(), Constants.Config.ClaudeSubscriptionDevelopmentOnly)
            .ValidateOnStart();

        builder.Services.AddHostedService<UnsavedRoomCleanupWorker>();

        builder.Services.AddSingleton<FakeRoomBuilderAi>();
        builder.Services.AddSingleton<FakeProductDescriber>();
        builder.Services.AddSingleton<FakeImageGenerator>();
        builder.Services.AddSingleton<IAiProviders, AiProviders>();
        builder.Services.AddSingleton<IAiSettingsStore, AiSettingsStore>();

        var configured = builder.Configuration.GetSection(Constants.Config.AiSection).Get<AiOptions>() ?? new AiOptions();

        builder.Services.AddSingleton(new Application.Objects.PanoramaSettings(configured.UseGptPanoramas));

        if (!configured.HasRealKeys)
        {
            return;
        }

        if (configured.UseClaudeSubscription)
        {
            builder.Services.AddSingleton<IClaudeCodeRunner, ClaudeCodeRunner>();
            builder.Services.AddSingleton<ClaudeCodeAsker>();
            builder.Services.AddKeyedSingleton<IRoomBuilderAi, ClaudeCodeRoomBuilderAi>(Constants.Ai.RealKey);
            builder.Services.AddKeyedSingleton<IProductDescriber, ClaudeCodeProductDescriber>(Constants.Ai.RealKey);
        }
        else
        {
            AddClaudeApi(builder);
        }

        AddFalImagesClient(builder);
        builder.Services.AddKeyedSingleton<IImageGenerator>(Constants.Ai.RealKey, (sp, _) => sp.GetRequiredService<FalImageGenerator>());
    }

    /// <summary>Claude through the API key: the production route.</summary>
    /// <param name="builder">The host builder.</param>
    private static void AddClaudeApi(IHostApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IAnthropicClient>(sp =>
        {
            var ai = sp.GetRequiredService<IOptions<AiOptions>>().Value;
            var client = new AnthropicClient { ApiKey = ai.AnthropicApiKey };

            return string.IsNullOrWhiteSpace(ai.AnthropicWorkspaceId)
                ? client
                : client.WithOptions(options => options with
                {
                    ExtraHeaders = new Dictionary<string, string> { [Constants.Ai.WorkspaceHeader] = ai.AnthropicWorkspaceId.Trim() },
                });
        });
        builder.Services.AddKeyedSingleton<IRoomBuilderAi, ClaudeRoomBuilderAi>(Constants.Ai.RealKey);
        builder.Services.AddKeyedSingleton<IProductDescriber, ClaudeProductDescriber>(Constants.Ai.RealKey);
    }

    /// <summary>
    /// The image model's HTTP client: the fal.ai key and a timeout per call, but no retries, since each submit is a paid
    /// job; the provider follows the queued job itself.
    /// </summary>
    /// <param name="builder">The host builder.</param>
    private static void AddFalImagesClient(IHostApplicationBuilder builder)
    {
#pragma warning disable EXTEXP0001 // RemoveAllResilienceHandlers is marked experimental
        builder.Services.AddHttpClient<FalImageGenerator>((sp, http) =>
                http.DefaultRequestHeaders.Authorization = new(Constants.Ai.FalAuthScheme, sp.GetRequiredService<IOptions<AiOptions>>().Value.FalKey))
            .RemoveAllResilienceHandlers()
            .AddResilienceHandler(Constants.Ai.Images.ResilienceName, resilience => resilience.AddTimeout(Constants.Ai.Images.CallTimeout));
#pragma warning restore EXTEXP0001
    }

    /// <summary>
    /// Prepares the database and storage before the API takes requests. Migrations run on startup
    /// only when <c>Database:MigrateOnStartup</c> is set (on in Development); production should
    /// apply them as a deployment step instead.
    /// </summary>
    /// <param name="services">The built app's services.</param>
    /// <param name="cancellationToken">Cancels the startup work.</param>
    public static async Task InitializeInfrastructureAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        if (configuration.GetValue<bool>(Constants.Config.MigrateOnStartup))
        {
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync(cancellationToken);
        }

        await scope.ServiceProvider.GetRequiredService<S3FileStorage>().EnsureBucketExistsAsync(cancellationToken);
    }

    /// <summary>Creates the S3 client for AWS or, when a service URL is set, a self-hosted store.</summary>
    /// <param name="options">Where the store is and how to sign in.</param>
    private static AmazonS3Client CreateS3Client(StorageOptions options)
    {
        var credentials = new BasicAWSCredentials(options.AccessKey, options.SecretKey);
        var config = new AmazonS3Config
        {
            // Only send and check checksums when S3 requires them: not every S3-compatible store supports the newer ones.
            RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
            ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED,
        };

        if (string.IsNullOrEmpty(options.ServiceUrl))
        {
            config.RegionEndpoint = RegionEndpoint.GetBySystemName(options.Region);
        }
        else
        {
            config.ServiceURL = options.ServiceUrl;
            config.AuthenticationRegion = options.Region;
            config.ForcePathStyle = true; // self-hosted stores don't do bucket subdomains
        }

        return new AmazonS3Client(credentials, config);
    }
}
