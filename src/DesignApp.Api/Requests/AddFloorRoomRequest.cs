namespace DesignApp.Api.Requests;

/// <summary>Body of <c>POST /api/floors/{id}/rooms</c>.</summary>
/// <param name="PlanId">The built room to put on the floor.</param>
internal sealed record AddFloorRoomRequest(Guid PlanId);
