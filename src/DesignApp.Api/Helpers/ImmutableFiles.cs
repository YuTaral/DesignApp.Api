using DesignApp.Application.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace DesignApp.Api.Helpers;

/// <summary>Streams stored files that never change once written.</summary>
internal static class ImmutableFiles
{
    /// <summary>Streams a stored file that never changes once written.</summary>
    /// <param name="key">The file's storage key.</param>
    /// <param name="storage">Where the file is stored.</param>
    /// <param name="response">Used to set the caching headers.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the file, or 404 when it is missing.</returns>
    public static async Task<Results<FileStreamHttpResult, NotFound>> StreamAsync(string key, IFileStorage storage, HttpResponse response, CancellationToken cancellationToken)
    {
        var file = await storage.OpenReadAsync(key, cancellationToken);

        if (file is null)
        {
            return TypedResults.NotFound();
        }

        // These files never change, so browsers can keep them for good. Vary on Origin so a copy
        // cached by a plain <img> is never reused for a CORS request (the 3D view's textures), which would fail.
        response.Headers.CacheControl = Constants.Http.ImmutableCache;
        response.Headers.Vary = Constants.Http.Origin;

        return TypedResults.Stream(file.Content, file.ContentType);
    }
}
