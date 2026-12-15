using DesignApp.Domain.Entities;

namespace DesignApp.Application.Objects;

/// <summary>A public design with its rooms' photos.</summary>
/// <param name="Design">The design.</param>
/// <param name="Rooms">Its rooms, in order.</param>
/// <param name="Votes">What people think of the design.</param>
public sealed record GalleryDesign(Design Design, IReadOnlyList<GalleryRoom> Rooms, GalleryVotes Votes);
