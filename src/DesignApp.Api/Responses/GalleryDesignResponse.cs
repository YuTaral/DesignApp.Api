using DesignApp.Application.Objects;

namespace DesignApp.Api.Responses;

/// <summary>A public design with its rooms' photos.</summary>
/// <param name="Id">The design's id.</param>
/// <param name="Name">Its name.</param>
/// <param name="Description">Its description; empty when there is none.</param>
/// <param name="PublishedAt">When it was made public.</param>
/// <param name="Rooms">Its rooms, in order.</param>
/// <param name="Votes">Its likes and dislikes, and the asking user's own vote.</param>
public sealed record GalleryDesignResponse(Guid Id, string Name, string Description, DateTimeOffset PublishedAt, List<GalleryRoomResponse> Rooms, GalleryVotesResponse Votes)
{
    /// <summary>The response for a design.</summary>
    /// <param name="design">The design.</param>
    public static GalleryDesignResponse From(GalleryDesign design)
    {
        return new(
            design.Design.Id,
            design.Design.Name,
            design.Design.Description,
            design.Design.PublishedAt ?? design.Design.CreatedAt,
            [.. design.Rooms.Select(GalleryRoomResponse.From)],
            GalleryVotesResponse.From(design.Votes));
    }
}
