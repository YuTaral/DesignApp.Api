using DesignApp.Api.Helpers;
using DesignApp.Api.Requests;
using DesignApp.Api.Responses;
using DesignApp.Application.Interfaces;
using DesignApp.Application.UseCases;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DesignApp.Api.Endpoints;

/// <summary>
/// The <c>/api/library</c> endpoints: the built-in designs and their photos.
/// </summary>
internal static class LibraryEndpoints
{
    /// <summary>Maps the library endpoints under <c>/library</c>.</summary>
    /// <param name="api">The <c>/api</c> route group.</param>
    /// <returns>The same group, for chaining.</returns>
    public static RouteGroupBuilder MapLibraryEndpoints(this RouteGroupBuilder api)
    {
        var library = api.MapGroup(Constants.Routes.Library).WithTags(Constants.OpenApi.LibraryTag);

        library.MapGet(Constants.Routes.Root, (ILibrary designs) => TypedResults.Ok(designs.Designs.Select(LibraryDesignResponse.From).ToList()))
            .WithName("ListLibrary")
            .WithSummary("Lists the built-in designs with their rooms and layouts.");

        library.MapGet(Constants.Routes.LibraryLayoutPhoto, GetPhoto)
            .WithName("GetLibraryLayoutPhoto")
            .WithSummary("Returns the photo of a library room's layout.");

        library.MapGet(Constants.Routes.LibraryDesignCover, GetCover)
            .WithName("GetLibraryDesignCover")
            .WithSummary("Returns a design's cover: its first six rooms in two rows of three, for lists.");

        library.MapGet(Constants.Routes.LibraryLayoutThumbnail, GetThumbnail)
            .WithName("GetLibraryLayoutThumbnail")
            .WithSummary($"Returns a small copy of a layout's photo ({DesignApp.Infrastructure.Constants.Library.ThumbnailWidth} px wide), for lists.");

        return api;
    }

    /// <summary><c>GET /api/library/{designId}/{roomId}/{layoutId}/photo</c>.</summary>
    /// <param name="designId">The library design's id.</param>
    /// <param name="roomId">The room's id inside it.</param>
    /// <param name="layoutId">The layout's id inside the room.</param>
    /// <param name="library">The library.</param>
    /// <param name="response">Used to set the caching headers.</param>
    /// <returns>200 with the JPEG, or 404.</returns>
    private static Results<FileStreamHttpResult, NotFound> GetPhoto(string designId, string roomId, string layoutId, ILibrary library, HttpResponse response)
    {
        if (!Cacheable(library.FindDesign(designId)?.FindRoom(roomId)?.FindLayout(layoutId), response))
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Stream(library.OpenPhoto(designId, roomId, layoutId), Application.Constants.ContentTypes.Jpeg);
    }

    /// <summary><c>GET /api/library/{designId}/cover</c>.</summary>
    /// <param name="designId">The library design's id.</param>
    /// <param name="library">The library.</param>
    /// <param name="response">Used to set the caching headers.</param>
    /// <returns>200 with the JPEG, or 404.</returns>
    private static Results<FileContentHttpResult, NotFound> GetCover(string designId, ILibrary library, HttpResponse response)
    {
        if (!Cacheable(library.FindDesign(designId), response))
        {
            return TypedResults.NotFound();
        }

        return TypedResults.File(library.Cover(designId), Application.Constants.ContentTypes.Jpeg);
    }

    /// <summary><c>GET /api/library/{designId}/{roomId}/{layoutId}/thumbnail</c>.</summary>
    /// <param name="designId">The library design's id.</param>
    /// <param name="roomId">The room's id inside it.</param>
    /// <param name="layoutId">The layout's id inside the room.</param>
    /// <param name="library">The library.</param>
    /// <param name="response">Used to set the caching headers.</param>
    /// <returns>200 with the JPEG, or 404.</returns>
    private static Results<FileContentHttpResult, NotFound> GetThumbnail(string designId, string roomId, string layoutId, ILibrary library, HttpResponse response)
    {
        if (!Cacheable(library.FindDesign(designId)?.FindRoom(roomId)?.FindLayout(layoutId), response))
        {
            return TypedResults.NotFound();
        }

        return TypedResults.File(library.Thumbnail(designId, roomId, layoutId), Application.Constants.ContentTypes.Jpeg);
    }

    /// <summary>
    /// Whether a library file's design or layout exists; when it does, the browser may keep the file
    /// (<see cref="Constants.Http.LibraryCache"/>), since library files change only with a new release.
    /// </summary>
    /// <param name="found">The design or layout, or <c>null</c> when the library has none.</param>
    /// <param name="response">Gets the caching headers.</param>
    private static bool Cacheable(object? found, HttpResponse response)
    {
        if (found is null)
        {
            return false;
        }

        response.Headers.CacheControl = Constants.Http.LibraryCache;

        return true;
    }
}
