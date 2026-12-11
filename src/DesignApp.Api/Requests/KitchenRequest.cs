using DesignApp.Domain.Objects;

using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Requests;

/// <summary>A fitted kitchen's modules, left to right, and how far its backsplash climbs the wall, as sent and as returned.</summary>
/// <param name="Columns">The modules.</param>
/// <param name="Panel">How far the backsplash climbs the wall; the usual height when missing.</param>
public sealed record KitchenRequest(IReadOnlyList<KitchenColumnRequest>? Columns, KitchenPanel Panel = KitchenPanel.Standard)
{
    /// <summary>The layout as the domain keeps it.</summary>
    /// <exception cref="Domain.Exceptions.DomainException">There are no modules, too many, or one is invalid.</exception>
    public KitchenLayout ToDomain()
    {
        var columns = (Columns ?? []).Select(column => column.ToDomain()).ToList();

        return new KitchenLayout(columns, Panel);
    }

    /// <summary>A layout as the API sends it.</summary>
    /// <param name="layout">The layout; <c>null</c> for none.</param>
    public static KitchenRequest? From(KitchenLayout? layout)
    {
        return layout is null ? null : new(layout.Columns.Select(KitchenColumnRequest.From).ToList(), layout.Panel);
    }
}
