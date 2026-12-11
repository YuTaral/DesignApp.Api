using DesignApp.Domain.Exceptions;

using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Objects;

/// <summary>
/// How one row of wall cabinets of a kitchen module is drawn apart from the room's cabinet style: its height, and its own
/// door style, handles and color.
/// </summary>
public sealed record KitchenWallStyle
{
    /// <summary>The room's style, and the row as high as the space leaves it (halved between two rows).</summary>
    public static readonly KitchenWallStyle Default = new();

    /// <summary>The row's height in centimetres; 0 for as high as the space leaves it.</summary>
    public double Height { get; }

    /// <summary>The row's door style; <c>null</c> for the room's.</summary>
    public CabinetFronts? Front { get; }

    /// <summary>The row's handles; <c>null</c> for the room's.</summary>
    public HandleStyle? Handles { get; }

    /// <summary>The row's color as "#RRGGBB"; <c>null</c> for the kitchen's.</summary>
    public string? Color { get; }

    /// <summary>Creates a row's style.</summary>
    /// <param name="height">Its height in centimetres, or 0 for automatic.</param>
    /// <param name="front">Its door style, or <c>null</c> for the room's.</param>
    /// <param name="handles">Its handles, or <c>null</c> for the room's.</param>
    /// <param name="color">Its color as "#RRGGBB", or <c>null</c> for the kitchen's.</param>
    /// <exception cref="DomainException">The height is not 0 or within the allowed range, or a choice is not in its list.</exception>
    public KitchenWallStyle(double height = 0, CabinetFronts? front = null, HandleStyle? handles = null, string? color = null)
    {
        var heightFits = height == 0 || (double.IsFinite(height) && height is >= Constants.Plans.MinKitchenWallRowCentimetres and <= Constants.Plans.MaxKitchenWallRowCentimetres);
        var known = (front is null || Enum.IsDefined(front.Value)) && (handles is null || Enum.IsDefined(handles.Value));
        var parsed = HexColor.TryParse(color, out var tint);

        if (!heightFits || !known || (color is not null && !parsed))
        {
            throw new DomainException(Constants.Messages.PlanKitchen);
        }

        (Height, Front, Handles, Color) = (height, front, handles, color is null ? null : tint.Value);
    }
}
