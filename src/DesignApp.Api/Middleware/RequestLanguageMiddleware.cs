using DesignApp.Api.Helpers;

namespace DesignApp.Api.Middleware;

/// <summary>Reads the language the web app asks for, so the problem texts of the answer can be in it.</summary>
internal static class RequestLanguageMiddleware
{
    /// <summary>Adds the middleware to the pipeline.</summary>
    /// <param name="app">The application.</param>
    public static IApplicationBuilder UseRequestLanguage(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            RequestLanguage.Set(context.Request.Headers[Constants.Languages.Header].ToString());

            await next();
        });
    }
}
