namespace DesignApp.Application.Objects;

/// <summary>Where a room is asked to be on a floor, before it is checked.</summary>
/// <param name="PlanId">The built room.</param>
/// <param name="X">Its left edge, in centimetres.</param>
/// <param name="Y">Its top edge, in centimetres.</param>
/// <param name="Turn">How far it is turned clockwise, in degrees.</param>
public sealed record FloorPlace(Guid PlanId, double X, double Y, int Turn);
