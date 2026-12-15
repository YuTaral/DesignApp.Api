using DesignApp.Application.Objects;

namespace DesignApp.Api.Responses;

/// <summary>One page of the gallery.</summary>
/// <param name="Items">The entries of the page.</param>
/// <param name="Total">How many entries match, over every page.</param>
/// <param name="Page">The page shown, from 1.</param>
/// <param name="PageSize">How many entries a full page holds.</param>
/// <param name="TotalPages">How many pages the matches fill (at least 1).</param>
public sealed record GalleryPageResponse(List<GalleryEntryResponse> Items, int Total, int Page, int PageSize, int TotalPages)
{
    /// <summary>The response for a page.</summary>
    /// <param name="page">The page.</param>
    public static GalleryPageResponse From(GalleryPage page)
    {
        return new([.. page.Items.Select(GalleryEntryResponse.From)], page.Total, page.Page, Application.Constants.Gallery.PageSize, page.TotalPages);
    }
}
