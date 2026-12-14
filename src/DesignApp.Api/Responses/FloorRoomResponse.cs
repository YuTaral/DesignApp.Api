namespace DesignApp.Api.Responses;

/// <summary>One room's place on a floor.</summary>
/// <param name="PlanId">The built room.</param>
/// <param name="X">Its left edge, in centimetres.</param>
/// <param name="Y">Its top edge, in centimetres.</param>
/// <param name="Turn">How far it is turned clockwise, in degrees.</param>
internal sealed record FloorRoomResponse(Guid PlanId, double X, double Y, int Turn);
