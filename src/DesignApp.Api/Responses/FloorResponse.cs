using DesignApp.Domain.Entities;


namespace DesignApp.Api.Responses;

/// <summary>A floor as the API returns it.</summary>
/// <param name="Id">The floor's id.</param>
/// <param name="DesignId">The design it is a floor of.</param>
/// <param name="Name">Its name.</param>
/// <param name="Rooms">The rooms on it and their places.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When its name or rooms last changed.</param>
internal sealed record FloorResponse(Guid Id, Guid DesignId, string Name, List<FloorRoomResponse> Rooms, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt)
{
    /// <summary>The response for a floor.</summary>
    /// <param name="floor">The floor.</param>
    public static FloorResponse From(Floor floor)
    {
        var rooms = floor.Rooms.Select(r => new FloorRoomResponse(r.PlanId, r.X, r.Y, r.Turn)).ToList();

        return new(floor.Id, floor.DesignId, floor.Name, rooms, floor.CreatedAt, floor.UpdatedAt);
    }
}
