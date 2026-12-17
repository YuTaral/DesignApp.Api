using DesignApp.Domain.Entities;
using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>A room whose photos anyone may see: it is public itself, or in a public design.</summary>
/// <param name="Room">The room.</param>
/// <param name="Title">Its plan's name, or a general name when it has no plan.</param>
/// <param name="RoomType">Its type, when it has a plan.</param>
/// <param name="Takes">Its photos, oldest first; none when the room only has its own photo.</param>
/// <param name="Votes">What people think of it when it is opened on its own; <c>null</c> inside a design.</param>
/// <param name="Plan">The room's plan, for its size; <c>null</c> for a room made from an uploaded photo.</param>
public sealed record GalleryRoom(Room Room, string Title, RoomType? RoomType, IReadOnlyList<PhotoTake> Takes, GalleryVotes? Votes = null, RoomPlan? Plan = null);
