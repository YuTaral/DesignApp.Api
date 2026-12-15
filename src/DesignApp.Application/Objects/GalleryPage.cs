namespace DesignApp.Application.Objects;

/// <summary>One page of the gallery, with how many entries match in all.</summary>
/// <param name="Items">The entries of the page.</param>
/// <param name="Total">How many entries match the query, over every page.</param>
/// <param name="Page">The page shown, from 1.</param>
public sealed record GalleryPage(IReadOnlyList<GalleryEntry> Items, int Total, int Page)
{
    /// <summary>How many pages the matches fill (at least 1).</summary>
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(Total / (double)Constants.Gallery.PageSize));
}
