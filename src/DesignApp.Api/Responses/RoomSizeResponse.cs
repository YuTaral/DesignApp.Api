namespace DesignApp.Api.Responses;

/// <summary>A room's size, from its plan.</summary>
/// <param name="Width">Its width, in metres.</param>
/// <param name="Length">Its length, in metres.</param>
/// <param name="Height">Its ceiling height, in metres.</param>
public sealed record RoomSizeResponse(double Width, double Length, double Height);
