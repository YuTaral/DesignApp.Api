using DesignApp.Domain.Exceptions;

using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Objects;

/// <summary>
/// A fitted kitchen's modules from left to right along its run, as seen from the front, and how far its backsplash climbs
/// the wall. Their widths are shares of the object's width: resizing the object stretches them all alike. Two layouts are
/// equal when their modules and panel are.
/// </summary>
public sealed record KitchenLayout
{
    /// <summary>The modules, left to right.</summary>
    public IReadOnlyList<KitchenColumn> Columns { get; }

    /// <summary>How far the backsplash climbs the wall behind the base units.</summary>
    public KitchenPanel Panel { get; }

    /// <summary>Keeps the modules.</summary>
    /// <param name="columns">The modules, left to right.</param>
    /// <param name="panel">How far the backsplash climbs the wall.</param>
    /// <exception cref="DomainException">There are no modules, too many, or the panel is not in its list.</exception>
    public KitchenLayout(IReadOnlyList<KitchenColumn> columns, KitchenPanel panel = KitchenPanel.Standard)
    {
        ArgumentNullException.ThrowIfNull(columns);

        if (columns.Count is 0 or > Constants.Plans.MaxKitchenColumns || columns.Any(column => column is null) || !Enum.IsDefined(panel))
        {
            throw new DomainException(Constants.Messages.PlanKitchen);
        }

        (Columns, Panel) = (columns.ToList().AsReadOnly(), panel);
    }

    /// <inheritdoc/>
    public bool Equals(KitchenLayout? other)
    {
        return other is not null && Panel == other.Panel && Columns.SequenceEqual(other.Columns);
    }

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        return Columns.Aggregate(HashCode.Combine(Panel), (hash, column) => HashCode.Combine(hash, column));
    }
}
