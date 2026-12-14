namespace DesignApp.Api.Requests;

/// <summary>Body of <c>PUT /api/floors/{id}</c>.</summary>
/// <param name="Name">The floor's name (1 to 80 characters).</param>
/// <param name="Rooms">Every room on the floor and its place; rooms left out are taken off.</param>
internal sealed record SaveFloorRequest(string? Name, List<FloorRoomRequest>? Rooms);
