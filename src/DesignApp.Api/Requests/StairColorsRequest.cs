using DesignApp.Domain.Objects;

namespace DesignApp.Api.Requests;

/// <summary>A staircase's step and riser colors, as sent and as returned.</summary>
/// <param name="Step">The top of each step as #RRGGBB.</param>
/// <param name="Riser">The riser as #RRGGBB.</param>
public sealed record StairColorsRequest(string? Step, string? Riser)
{
    /// <summary>The colors as the domain keeps them.</summary>
    /// <exception cref="Domain.Exceptions.DomainException">A color is invalid.</exception>
    public StairColors ToDomain()
    {
        return new StairColors(HexColor.Parse(Step ?? ""), HexColor.Parse(Riser ?? ""));
    }

    /// <summary>Colors as the API sends them.</summary>
    /// <param name="colors">The colors; <c>null</c> for none.</param>
    public static StairColorsRequest? From(StairColors? colors)
    {
        return colors is null ? null : new(colors.Step.Value, colors.Riser.Value);
    }
}
