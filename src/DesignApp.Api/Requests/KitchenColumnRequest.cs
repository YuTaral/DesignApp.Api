using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Requests;

/// <summary>One module of a fitted kitchen, as sent and as returned.</summary>
/// <param name="Width">Its width along the run, in centimetres.</param>
/// <param name="Lower">What stands on the floor.</param>
/// <param name="Middle">What sits between the worktop and the wall cabinets.</param>
/// <param name="Upper">What hangs on the wall above: the first row.</param>
/// <param name="Upper2">What hangs above the first row.</param>
/// <param name="UpperStyle">How the first row is drawn; the room's style when missing.</param>
/// <param name="Upper2Style">How the second row is drawn; the room's style when missing.</param>
/// <param name="LowerHandles">The base or tall cabinet handle override. Null inherits the room's.</param>
public sealed record KitchenColumnRequest(double Width, KitchenLower Lower, KitchenMiddle Middle = KitchenMiddle.None, KitchenUpper Upper = KitchenUpper.None,
    KitchenUpper Upper2 = KitchenUpper.None, KitchenWallStyleRequest? UpperStyle = null, KitchenWallStyleRequest? Upper2Style = null, HandleStyle? LowerHandles = null)
{
    /// <summary>The module as the domain keeps it.</summary>
    /// <exception cref="Domain.Exceptions.DomainException">The width or a choice is invalid, a tall module has something above it, or a second row stands on nothing.</exception>
    public KitchenColumn ToDomain()
    {
        return new KitchenColumn(Width, Lower, Middle, Upper, Upper2, UpperStyle?.ToDomain(), Upper2Style?.ToDomain(), LowerHandles);
    }

    /// <summary>A module as the API sends it.</summary>
    /// <param name="column">The module.</param>
    public static KitchenColumnRequest From(KitchenColumn column)
    {
        return new(column.Width, column.Lower, column.Middle, column.Upper, column.Upper2,
            KitchenWallStyleRequest.From(column.UpperStyle), KitchenWallStyleRequest.From(column.Upper2Style), column.LowerHandles);
    }
}
