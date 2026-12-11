using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Application.Objects;

/// <summary>A room the user starts building from scratch (see <see cref="UseCases.CreatePlan"/>).</summary>
/// <param name="Name">Its name (may be empty).</param>
/// <param name="RoomType">What kind of room it is.</param>
/// <param name="Width">The width, in metres.</param>
/// <param name="Length">The length, in metres.</param>
/// <param name="Height">The ceiling height, in metres.</param>
/// <param name="WallColor">The walls' color.</param>
/// <param name="FloorColor">The floor's color.</param>
/// <param name="FloorType">What the floor is made of.</param>
/// <param name="AiMode">The AI its photos are made with.</param>
/// <param name="Furnish">Whether it starts with a suggested layout; otherwise it is empty.</param>
/// <param name="Finish">
/// How the walls and ceiling are finished and lit; when <c>null</c>, one suited to the room type for a furnished room,
/// else <see cref="RoomFinish.Default"/>.
/// </param>
/// <param name="DesignId">The design the room is started from, whose photos go into it; none when missing.</param>
/// <param name="NewDesign">Without a design: the new design its photos go into, made with the first one.</param>
/// <param name="FloorTiles">A tiled floor's own pattern (chosen with the floor); the finish's when <c>null</c>.</param>
public sealed record NewPlan(string Name, RoomType RoomType, double Width, double Length, double Height, HexColor WallColor,
    HexColor FloorColor, FloorType FloorType, AiMode AiMode, bool Furnish, RoomFinish? Finish = null, Guid? DesignId = null,
    DesignDetails? NewDesign = null, TilePattern? FloorTiles = null);
