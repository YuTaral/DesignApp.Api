namespace DesignApp.Infrastructure.Ai;

/// <summary>
/// How the real AI is tuned: for now the room builder's image model. Stored as the single row of the
/// <c>ai_settings</c> table, so a change (for now in pgAdmin, later in an admin app) applies to the next photo
/// without a rebuild or restart. The API keys are not here; they stay in the configuration's secrets.
/// </summary>
public sealed class AiSettings
{
    /// <summary>The row's id; there is only ever row <see cref="Constants.Persistence.AiSettingsRowId"/>.</summary>
    public int Id { get; set; } = Constants.Persistence.AiSettingsRowId;

    /// <summary>The room builder's image model (its queue address on fal.ai) that turns a 3D view into a photo.</summary>
    public string ImageEndpoint { get; set; } = Constants.Ai.Defaults.ImageEndpoint;

    /// <summary>
    /// What is wrong with the values, if anything. The row is edited by hand for now, so a typo must
    /// stop the run with a clear reason instead of sending a broken request.
    /// </summary>
    /// <returns>One message per problem; empty when the settings can be used.</returns>
    public IReadOnlyList<string> Problems()
    {
        var problems = new List<string>();

        if (!Uri.TryCreate(ImageEndpoint, UriKind.Absolute, out var image) || image.Scheme != Uri.UriSchemeHttps)
        {
            problems.Add(Constants.Messages.InvalidAiSetting(nameof(ImageEndpoint), Constants.Ai.Rules.HttpsUrl));
        }

        return problems;
    }
}
