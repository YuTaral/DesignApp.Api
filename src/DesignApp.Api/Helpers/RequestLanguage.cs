namespace DesignApp.Api.Helpers;

/// <summary>The language of the request being answered, so the texts sent back can be in it.</summary>
internal static class RequestLanguage
{
    private static readonly AsyncLocal<string?> Code = new();

    /// <summary>The language the current request asked for: <c>en</c> or <c>bg</c>.</summary>
    public static string Current
    {
        get { return Code.Value ?? Constants.Languages.English; }
    }

    /// <summary>Remembers the language of the request that is being handled.</summary>
    /// <param name="acceptLanguage">The request's <c>Accept-Language</c> header, if any.</param>
    public static void Set(string? acceptLanguage)
    {
        Code.Value = Pick(acceptLanguage);
    }

    /// <summary>The supported language that comes first in an <c>Accept-Language</c> value, else English.</summary>
    /// <param name="acceptLanguage">The header's value, such as <c>bg,en;q=0.8</c>.</param>
    public static string Pick(string? acceptLanguage)
    {
        var tags = (acceptLanguage ?? "").Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        foreach (var tag in tags)
        {
            var primary = tag.Split(';')[0].Split('-')[0].ToLowerInvariant();

            if (primary == Constants.Languages.Bulgarian)
            {
                return Constants.Languages.Bulgarian;
            }

            if (primary == Constants.Languages.English)
            {
                return Constants.Languages.English;
            }
        }

        return Constants.Languages.English;
    }
}
