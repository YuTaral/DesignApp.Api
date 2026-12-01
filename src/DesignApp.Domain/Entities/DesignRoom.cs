namespace DesignApp.Domain.Entities;

/// <summary>One room of a design.</summary>
public sealed class DesignRoom
{
    /// <summary>The room.</summary>
    public Guid RoomId { get; private set; }
    /// <summary>Where it is in the design's order (the order rooms were added).</summary>
    public int Position { get; private set; }

    private DesignRoom() { } // for EF Core

    /// <summary>A room of the design.</summary>
    /// <param name="roomId">The room.</param>
    /// <param name="position">Its place in the design.</param>
    internal DesignRoom(Guid roomId, int position)
    {
        (RoomId, Position) = (roomId, position);
    }
}
