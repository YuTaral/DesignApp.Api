using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Requests;

/// <summary>How one row of a kitchen module's wall cabinets is drawn, as sent and as returned.</summary>
/// <param name="Height">The row's height in centimetres; 0 for automatic.</param>
/// <param name="Front">Its door style; null for the room's.</param>
/// <param name="Handles">Its handles; null for the room's.</param>
/// <param name="Color">Its color as "#RRGGBB"; null for the kitchen's.</param>
public sealed record KitchenWallStyleRequest(double Height = 0, CabinetFronts? Front = null, HandleStyle? Handles = null, string? Color = null)
{
    /// <summary>The style as the domain keeps it.</summary>
    /// <exception cref="Domain.Exceptions.DomainException">The height or a choice is invalid.</exception>
    public KitchenWallStyle ToDomain()
    {
        return new KitchenWallStyle(Height, Front, Handles, Color);
    }

    /// <summary>A style as the API sends it.</summary>
    /// <param name="style">The style.</param>
    public static KitchenWallStyleRequest From(KitchenWallStyle style)
    {
        return new(style.Height, style.Front, style.Handles, style.Color);
    }
}
