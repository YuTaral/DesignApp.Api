using System.Text.RegularExpressions;

namespace DesignApp.Api.Helpers;

/// <summary>Puts the texts of problem answers into the language of the request.</summary>
internal static class ErrorText
{
    private const string Rest = "{rest}";

    /// <summary>The text in the request's language; the English text itself when it has no translation.</summary>
    /// <param name="text">An English message or problem title.</param>
    public static string Translate(string text)
    {
        return Translate(text, RequestLanguage.Current);
    }

    /// <summary>The text in a language; the English text itself when it has no translation.</summary>
    /// <param name="text">An English message or problem title.</param>
    /// <param name="language">The language code.</param>
    public static string Translate(string text, string language)
    {
        if (language != Constants.Languages.Bulgarian)
        {
            return text;
        }

        if (Constants.Languages.BulgarianTexts.TryGetValue(text, out var known))
        {
            return known;
        }

        foreach (var (pattern, bulgarian) in Constants.Languages.BulgarianPatterns)
        {
            var match = Regex.Match(text, pattern, RegexOptions.CultureInvariant);

            if (!match.Success)
            {
                continue;
            }

            return bulgarian.Contains(Rest)
                ? Fill(bulgarian, match, language)
                : match.Result(bulgarian);
        }

        return text;
    }

    private static string Fill(string bulgarian, Match match, string language)
    {
        var rest = Translate(match.Groups[2].Value, language);
        var head = match.Result(bulgarian[..bulgarian.IndexOf(Rest, StringComparison.Ordinal)]);

        return head + rest;
    }
}
