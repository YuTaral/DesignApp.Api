namespace DesignApp.Api.Requests;

/// <summary>One room's place on a floor.</summary>
/// <param name="PlanId">The built room.</param>
/// <param name="X">Its left edge, in centimetres.</param>
/// <param name="Y">Its top edge, in centimetres.</param>
/// <param name="Turn">How far it is turned clockwise: 0, 90, 180 or 270 degrees.</param>
internal sealed record FloorRoomRequest(Guid PlanId, double X, double Y, int Turn);
