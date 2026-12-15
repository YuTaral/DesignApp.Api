using Microsoft.AspNetCore.Http.HttpResults;

namespace DesignApp.Api.Helpers;

/// <summary>The problem answers the endpoints share.</summary>
internal static class Problems
{
    /// <summary>A 400 Bad Request problem the user can read.</summary>
    /// <param name="detail">What is wrong, shown to the user.</param>
    /// <param name="title">The problem's title.</param>
    public static ProblemHttpResult BadRequest(string detail, string title)
    {
        return Problem(detail, StatusCodes.Status400BadRequest, title);
    }

    /// <summary>A problem answer with its texts in the language of the request.</summary>
    /// <param name="detail">What is wrong, shown to the user.</param>
    /// <param name="status">The HTTP status.</param>
    /// <param name="title">The problem's title.</param>
    public static ProblemHttpResult Problem(string detail, int status, string title)
    {
        return TypedResults.Problem(ErrorText.Translate(detail), statusCode: status, title: ErrorText.Translate(title));
    }
}
