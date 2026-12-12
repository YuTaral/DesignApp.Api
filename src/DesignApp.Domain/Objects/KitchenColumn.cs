using DesignApp.Domain.Exceptions;

using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Objects;

/// <summary>
/// One module of a fitted kitchen: a slice of its run with what stands on the floor there, what sits on the worktop
/// against the wall and what hangs above, in one row or two. A tall module (a fridge, a pantry, an oven tower) fills the
/// whole height, so it has nothing in the middle or above.
/// </summary>
public sealed record KitchenColumn
{
    /// <summary>Its width along the run, in centimetres.</summary>
    public double Width { get; }

    /// <summary>What stands on the floor.</summary>
    public KitchenLower Lower { get; }

    /// <summary>Handles on the base or tall cabinet doors and drawers. Null inherits the room setting.</summary>
    public HandleStyle? LowerHandles { get; }

    /// <summary>What sits between the worktop and the wall cabinets.</summary>
    public KitchenMiddle Middle { get; }

    /// <summary>What hangs on the wall above: the first (lower) row.</summary>
    public KitchenUpper Upper { get; }

    /// <summary>What hangs above the first row: a second row of wall cabinets or shelves.</summary>
    public KitchenUpper Upper2 { get; }

    /// <summary>How the first row is drawn.</summary>
    public KitchenWallStyle UpperStyle { get; }

    /// <summary>How the second row is drawn.</summary>
    public KitchenWallStyle Upper2Style { get; }

    /// <summary>Creates a module.</summary>
    /// <param name="width">Its width, in centimetres.</param>
    /// <param name="lower">What stands on the floor.</param>
    /// <param name="middle">What sits between the worktop and the wall cabinets.</param>
    /// <param name="upper">What hangs above: the first row.</param>
    /// <param name="upper2">What hangs above the first row.</param>
    /// <param name="upperStyle">How the first row is drawn; the room's style when missing.</param>
    /// <param name="upper2Style">How the second row is drawn; the room's style when missing.</param>
    /// <param name="lowerHandles">The floor unit's handles, or null to inherit the room's.</param>
    /// <exception cref="DomainException">The width is outside the allowed range, a choice is not in its list, a tall module has something above it, something stands on a hob, or a second row has no cabinets or shelves under it.</exception>
    public KitchenColumn(double width, KitchenLower lower, KitchenMiddle middle = KitchenMiddle.None, KitchenUpper upper = KitchenUpper.None,
        KitchenUpper upper2 = KitchenUpper.None, KitchenWallStyle? upperStyle = null, KitchenWallStyle? upper2Style = null, HandleStyle? lowerHandles = null)
    {
        var inRange = double.IsFinite(width) && width is >= Constants.Plans.MinKitchenColumnCentimetres and <= Constants.Plans.MaxKitchenColumnCentimetres;
        var known = Enum.IsDefined(lower) && Enum.IsDefined(middle) && Enum.IsDefined(upper) && Enum.IsDefined(upper2)
            && (lowerHandles is null || Enum.IsDefined(lowerHandles.Value));
        var bare = middle == KitchenMiddle.None && upper == KitchenUpper.None && upper2 == KitchenUpper.None;
        var stacked = upper2 == KitchenUpper.None || upper is KitchenUpper.Cabinet or KitchenUpper.GlassCabinet or KitchenUpper.OpenShelves;
        var overHob = lower == KitchenLower.Hob && middle != KitchenMiddle.None;

        if (!inRange || !known || !stacked || overHob || (Tall(lower) && !bare))
        {
            throw new DomainException(Constants.Messages.PlanKitchen);
        }

        LowerHandles = lowerHandles;
        (Width, Lower, Middle, Upper, Upper2) = (width, lower, middle, upper, upper2);
        (UpperStyle, Upper2Style) = (upperStyle ?? KitchenWallStyle.Default, upper2Style ?? KitchenWallStyle.Default);
    }

    /// <summary>Whether it fills the whole height.</summary>
    public bool IsTall
    {
        get { return Tall(Lower); }
    }

    private static bool Tall(KitchenLower lower)
    {
        return lower is KitchenLower.TallCabinet or KitchenLower.Pantry or KitchenLower.TallFridge
            or KitchenLower.OvenTower or KitchenLower.DoubleOvenTower;
    }
}
