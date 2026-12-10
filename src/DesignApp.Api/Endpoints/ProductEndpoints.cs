using DesignApp.Api.Helpers;
using DesignApp.Api.Requests;
using DesignApp.Api.Responses;
using DesignApp.Application.Interfaces;
using DesignApp.Application.Objects;
using DesignApp.Application.UseCases;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DesignApp.Api.Endpoints;

/// <summary>The <c>/api/products</c> endpoints: products users marked on a photo and shared with everyone.</summary>
internal static class ProductEndpoints
{
    /// <summary>Maps the product endpoints under <c>/products</c>.</summary>
    /// <param name="api">The <c>/api</c> route group.</param>
    /// <returns>The same group, for chaining.</returns>
    public static RouteGroupBuilder MapProductEndpoints(this RouteGroupBuilder api)
    {
        var products = api.MapGroup(Constants.Routes.Products).WithTags(Constants.OpenApi.ProductsTag);
        var fields = "`name`, `category`, `shape` (`Box`, `Cylinder` or `WallBox`), `width`, `depth`, `height` (centimetres), `color` (#RRGGBB), optionally `material` and `notes`, and the marked part of " +
            "the source photo as shares of it from 0 to 1: `selectionX`, `selectionY`, `selectionWidth`, `selectionHeight`.";

        products.MapPost(Constants.Routes.Root, UploadAsync)
            .WithName("UploadProduct")
            .WithSummary("Shares a product marked on a photo: its cropped image, that photo and what the user says about it.")
            .WithDescription($"Send multipart form data: `image` (the crop) and `source` (the photo it was marked on), each JPEG, PNG or WebP up to {Application.Constants.Photos.MaxUploadMegabytes} MB, and {fields} " +
                "Everyone can then choose the product; only a signed-in user can share one.")
            .DisableAntiforgery() // the cookies are SameSite=Lax, so another site's form posts arrive without them
            .RequireRateLimiting(Constants.RateLimits.UploadsPolicy);
        products.MapPost(Constants.Routes.ProductSuggest, SuggestAsync)
            .WithName("SuggestProduct")
            .WithSummary("Lets the AI of a plan suggest a product's details from its cropped photo. Nothing is saved.")
            .WithDescription($"Send multipart form data: `image` (JPEG, PNG or WebP up to {Application.Constants.Photos.MaxUploadMegabytes} MB) and `planId` (the plan being built; its AI mode decides who reads the photo). Only signed-in users; the real AI costs a cent or two.")
            .DisableAntiforgery()
            .RequireRateLimiting(Constants.RateLimits.UploadsPolicy);
        products.MapPut(Constants.Routes.ById, UpdateAsync)
            .WithName("UpdateProduct")
            .WithSummary("Changes a product the user shared.")
            .WithDescription($"Send multipart form data with {fields} `image` and `source` are only needed when they changed.")
            .DisableAntiforgery()
            .RequireRateLimiting(Constants.RateLimits.UploadsPolicy);
        products.MapGet(Constants.Routes.Root, ListAsync)
            .WithName("ListProducts")
            .WithSummary("Lists products anyone shared, by category and name, saying which are the user's own.")
            .WithDescription("Optional query: `category` to list one category only, `ids` (comma separated, at most 100) for those products only, and `skip` and `take` (default 40, at most 100) to page through a long list.");
        products.MapGet(Constants.Routes.ProductImage, GetImageAsync)
            .WithName("GetProductImage")
            .WithSummary("Streams a product's cropped image.");
        products.MapGet(Constants.Routes.ProductSource, GetSourceAsync)
            .WithName("GetProductSource")
            .WithSummary("Streams the photo a product was marked on.");
        products.MapDelete(Constants.Routes.ById, DeleteAsync)
            .WithName("DeleteProduct")
            .WithSummary("Removes a product the user shared. Rooms that already hold it keep it.");

        return api;
    }

    /// <summary><c>POST /api/products</c>: stores the images and shares the product.</summary>
    /// <param name="image">The cropped image.</param>
    /// <param name="source">The photo it was marked on.</param>
    /// <param name="details">What the user says about it.</param>
    /// <param name="uploadProduct">The use case.</param>
    /// <param name="currentUser">Who shares it.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>201 with the product, 400 when it can't be shared, or 413 for a too large image.</returns>
    private static async Task<Results<Created<UploadedProductResponse>, ProblemHttpResult>> UploadAsync(
        IFormFile image, IFormFile source, [AsParameters] ProductFields details, UploadProduct uploadProduct, ICurrentUser currentUser, CancellationToken cancellationToken)
    {
        if (Math.Max(image.Length, source.Length) > Application.Constants.Photos.MaxUploadBytes)
        {
            return TypedResults.Problem(Constants.Messages.PhotoTooLarge, statusCode: StatusCodes.Status413PayloadTooLarge, title: Constants.Titles.PhotoTooLarge);
        }

        await using var content = image.OpenReadStream();
        await using var original = source.OpenReadStream();
        var outcome = await uploadProduct.HandleAsync(content, original, details.ToDetails().ToProduct(), cancellationToken);

        if (!outcome.Succeeded)
        {
            return Problems.BadRequest(outcome.Error, Constants.Titles.ProductFailed);
        }

        var product = outcome.Value;

        return TypedResults.Created(Constants.Routes.ProductImageUrl(product.Id, product.UpdatedAt), UploadedProductResponse.From(product, currentUser.Id));
    }

    /// <summary><c>POST /api/products/suggest</c>: the plan's AI reads the photo into suggested details.</summary>
    /// <param name="image">The cropped photo.</param>
    /// <param name="planId">The plan being built.</param>
    /// <param name="suggest">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the suggestion, 400 when it can't be made, 404 when the user has no such plan, or 413 for a too large image.</returns>
    private static async Task<Results<Ok<ProductSuggestionResponse>, ProblemHttpResult, NotFound>> SuggestAsync(
        IFormFile image, [FromForm(Name = "planId")] Guid planId, SuggestProductDetails suggest, CancellationToken cancellationToken)
    {
        if (image.Length > Application.Constants.Photos.MaxUploadBytes)
        {
            return TypedResults.Problem(Constants.Messages.PhotoTooLarge, statusCode: StatusCodes.Status413PayloadTooLarge, title: Constants.Titles.PhotoTooLarge);
        }

        await using var content = image.OpenReadStream();
        var outcome = await suggest.HandleAsync(planId, content, cancellationToken);

        if (outcome is null)
        {
            return TypedResults.NotFound();
        }

        return outcome.Succeeded ? TypedResults.Ok(ProductSuggestionResponse.From(outcome.Value)) : Problems.BadRequest(outcome.Error, Constants.Titles.ProductFailed);
    }

    /// <summary><c>PUT /api/products/{id}</c>: changes one of the user's products.</summary>
    /// <param name="id">The product's id.</param>
    /// <param name="details">What the user says about it now.</param>
    /// <param name="updateProduct">The use case.</param>
    /// <param name="currentUser">Who changes it.</param>
    /// <param name="request">Read for the optional images.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the product, 400 when it can't be changed, 404 when the user has no such product, or 413 for a too large image.</returns>
    private static async Task<Results<Ok<UploadedProductResponse>, NotFound, ProblemHttpResult>> UpdateAsync(
        Guid id, [AsParameters] ProductFields details, UpdateProduct updateProduct, ICurrentUser currentUser, HttpRequest request, CancellationToken cancellationToken)
    {
        var form = await request.ReadFormAsync(cancellationToken);
        var image = form.Files.GetFile("image");
        var source = form.Files.GetFile("source");

        if (Math.Max(image?.Length ?? 0, source?.Length ?? 0) > Application.Constants.Photos.MaxUploadBytes)
        {
            return TypedResults.Problem(Constants.Messages.PhotoTooLarge, statusCode: StatusCodes.Status413PayloadTooLarge, title: Constants.Titles.PhotoTooLarge);
        }

        await using var content = image?.OpenReadStream();
        await using var original = source?.OpenReadStream();
        var outcome = await updateProduct.HandleAsync(id, content, original, details.ToDetails().ToProduct(), cancellationToken);

        if (!outcome.Succeeded)
        {
            return outcome.Error == DesignApp.Domain.Constants.Messages.ProductMissing ? TypedResults.NotFound() : Problems.BadRequest(outcome.Error, Constants.Titles.ProductFailed);
        }

        return TypedResults.Ok(UploadedProductResponse.From(outcome.Value, currentUser.Id));
    }

    /// <summary><c>GET /api/products</c>: the shared products that match, one page.</summary>
    /// <param name="category">Only this category, when given.</param>
    /// <param name="ids">Only these products (comma separated), when given.</param>
    /// <param name="skip">How many matching products to leave out first.</param>
    /// <param name="take">How many to list at most.</param>
    /// <param name="getProducts">The use case.</param>
    /// <param name="currentUser">Who asks, to mark their own products.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the products, or 400 for a category or id that doesn't exist.</returns>
    private static async Task<Results<Ok<List<UploadedProductResponse>>, ProblemHttpResult>> ListAsync(
        string? category, string? ids, int? skip, int? take, GetProducts getProducts, ICurrentUser currentUser, CancellationToken cancellationToken)
    {
        DesignApp.Domain.Constants.ProductCategory? only = null;
        List<Guid>? onlyIds = null;

        if (!string.IsNullOrWhiteSpace(category))
        {
            if (!Enum.TryParse<DesignApp.Domain.Constants.ProductCategory>(category, ignoreCase: true, out var parsed) || !Enum.IsDefined(parsed))
            {
                return Problems.BadRequest(DesignApp.Domain.Constants.Messages.ProductFields, Constants.Titles.ProductFailed);
            }

            only = parsed;
        }

        if (!string.IsNullOrWhiteSpace(ids))
        {
            var parts = ids.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            onlyIds = [.. parts.Where(p => Guid.TryParse(p, out _)).Select(Guid.Parse)];
        }

        var query = new ProductQuery(only, onlyIds, skip ?? 0, take ?? Application.Constants.Products.PageSize);
        var page = await getProducts.HandleAsync(query, cancellationToken);

        return TypedResults.Ok(page.Select(p => UploadedProductResponse.From(p, currentUser.Id)).ToList());
    }

    /// <summary><c>GET /api/products/{id}/image</c>: streams a product's cropped image.</summary>
    /// <param name="id">The product's id.</param>
    /// <param name="cutout">Whether to request the transparent product preview when available.</param>
    /// <param name="getProducts">The use case.</param>
    /// <param name="storage">Where the image is stored.</param>
    /// <param name="cutouts">Derives a transparent preview from the crop.</param>
    /// <param name="response">Used to set the caching headers.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the product image, or 404 when it is missing.</returns>
    private static async Task<Results<FileStreamHttpResult, FileContentHttpResult, NotFound>> GetImageAsync(
        Guid id, [FromQuery] bool? cutout, GetProducts getProducts, IFileStorage storage, IProductCutout cutouts, HttpResponse response,
        CancellationToken cancellationToken)
    {
        var product = await getProducts.FindAsync(id, cancellationToken);

        if (product is null)
        {
            return TypedResults.NotFound();
        }

        var stored = await ImmutableFiles.StreamAsync(product.ImageKey, storage, response, cancellationToken);

        if (stored.Result is not FileStreamHttpResult file)
        {
            return TypedResults.NotFound();
        }

        if (cutout is not true)
        {
            return file;
        }

        await using var stream = file.FileStream;
        using var bytes = new MemoryStream();
        await stream.CopyToAsync(bytes, cancellationToken);
        var original = bytes.ToArray();
        var foreground = cutouts.Create(original);

        return foreground is null ? TypedResults.File(original, file.ContentType) : TypedResults.File(foreground, Constants.Http.Png);
    }

    /// <summary><c>GET /api/products/{id}/source</c>: streams the photo a product was marked on.</summary>
    /// <param name="id">The product's id.</param>
    /// <param name="getProducts">The use case.</param>
    /// <param name="storage">Where the photo is stored.</param>
    /// <param name="response">Used to set the caching headers.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>200 with the JPEG, or 404 when the product or its photo is missing.</returns>
    private static async Task<Results<FileStreamHttpResult, NotFound>> GetSourceAsync(
        Guid id, GetProducts getProducts, IFileStorage storage, HttpResponse response, CancellationToken cancellationToken)
    {
        var product = await getProducts.FindAsync(id, cancellationToken);

        return product is null || product.SourceKey.Length == 0 ? TypedResults.NotFound() : await ImmutableFiles.StreamAsync(product.SourceKey, storage, response, cancellationToken);
    }

    /// <summary><c>DELETE /api/products/{id}</c>: removes one of the user's products.</summary>
    /// <param name="id">The product's id.</param>
    /// <param name="deleteProduct">The use case.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects.</param>
    /// <returns>204, or 404 when the user has no such product.</returns>
    private static async Task<Results<NoContent, NotFound>> DeleteAsync(Guid id, DeleteProduct deleteProduct, CancellationToken cancellationToken)
    {
        var deleted = await deleteProduct.HandleAsync(id, cancellationToken);

        return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
    }
}
