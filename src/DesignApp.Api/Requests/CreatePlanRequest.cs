using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Requests;

/// <summary>The body of <c>POST /api/plans</c>: a room to build, with its walls.</summary>
/// <param name="Name">Its name; may be empty.</param>
/// <param name="RoomType">What kind of room it is, which decides the common objects offered.</param>
/// <param name="Width">The width, in metres.</param>
/// <param name="Length">The length, in metres.</param>
/// <param name="Height">The ceiling height, in metres.</param>
/// <param name="WallColor">The walls' color as #RRGGBB.</param>
/// <param name="FloorColor">The floor's color as #RRGGBB.</param>
/// <param name="FloorType">What the floor is made of (Wood when missing).</param>
/// <param name="Furnish">Whether it starts with a suggested layout of furniture, windows and a door sized for it (yes when missing).</param>
/// <param name="Finish">
/// How the walls and ceiling are finished and lit; when missing, one suited to the room type for a furnished room (tiles
/// in a bathroom, an accent wall behind a bed), else painted walls with a white ceiling.
/// </param>
/// <param name="DesignId">The design the room is started from (Add room on its page): its photos go into it. None when missing.</param>
/// <param name="NewDesign">Without a design: the new design the room's photos go into, made with the first one.</param>
/// <param name="FloorTiles">A tiled floor's pattern, chosen with the floor; the room's default when missing.</param>
public sealed record CreatePlanRequest(string? Name, RoomType RoomType, double Width, double Length, double Height, string? WallColor, string? FloorColor,
    FloorType FloorType = FloorType.Wood, bool Furnish = true, RoomFinishRequest? Finish = null, Guid? DesignId = null,
    NewDesignRequest? NewDesign = null, TilePattern? FloorTiles = null);
