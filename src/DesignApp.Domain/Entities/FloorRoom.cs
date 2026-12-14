using DesignApp.Domain.Exceptions;

using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Entities;

/// <summary>One room on a floor: which, where its top-left corner is, and how it is turned.</summary>
public sealed class FloorRoom
{
    /// <summary>The built room.</summary>
    public Guid PlanId { get; private set; }
    /// <summary>Its left edge on the floor, in centimetres.</summary>
    public double X { get; private set; }
    /// <summary>Its top edge on the floor, in centimetres.</summary>
    public double Y { get; private set; }
    /// <summary>How far it is turned clockwise, in degrees: 0, 90, 180 or 270.</summary>
    public int Turn { get; private set; }

    private FloorRoom() { } // for EF Core

    /// <summary>A room's place on a floor.</summary>
    /// <param name="planId">The built room.</param>
    /// <param name="x">Its left edge, in centimetres.</param>
    /// <param name="y">Its top edge, in centimetres.</param>
    /// <param name="turn">Its turn in degrees.</param>
    /// <exception cref="DomainException">The place is out of bounds or the turn isn't a quarter.</exception>
    public FloorRoom(Guid planId, double x, double y, int turn)
    {
        PlanId = planId;
        MoveTo(x, y, turn);
    }

    /// <summary>Why a room can't be here, or <c>null</c> when it can.</summary>
    /// <param name="x">Its left edge, in centimetres.</param>
    /// <param name="y">Its top edge, in centimetres.</param>
    /// <param name="turn">Its turn in degrees.</param>
    public static string? PlaceProblem(double x, double y, int turn)
    {
        var inside = Math.Abs(x) <= Floors.MaxPosition && Math.Abs(y) <= Floors.MaxPosition;

        return inside && turn is 0 or 90 or 180 or 270 ? null : Constants.Messages.FloorPlace;
    }

    /// <summary>Moves and turns the room.</summary>
    /// <param name="x">Its left edge, in centimetres.</param>
    /// <param name="y">Its top edge, in centimetres.</param>
    /// <param name="turn">Its turn in degrees.</param>
    /// <exception cref="DomainException">The place is out of bounds or the turn isn't a quarter.</exception>
    internal void MoveTo(double x, double y, int turn)
    {
        if (PlaceProblem(x, y, turn) is string problem)
        {
            throw new DomainException(problem);
        }

        (X, Y, Turn) = (x, y, turn);
    }
}
