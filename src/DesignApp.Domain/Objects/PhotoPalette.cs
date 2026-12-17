using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Objects;

/// <summary>Temporary colors for upholstery, cabinetry, accents and details in a photo run.</summary>
public sealed record PhotoPalette(HexColor Fabric, HexColor Cabinet, HexColor Accent, HexColor Detail)
{
    /// <summary>Read the four ordered swatches from a photo or panorama form. Missing means original colors.</summary>
    public static bool TryRead(string? value, out PhotoPalette? palette)
    {
        palette = null;
        if (value is null)
        {
            return true;
        }

        const int swatches = 4;
        if (value.Length != swatches * (Colors.Length + 1) - 1 ||
            value.Split(',') is not [var fabric, var cabinet, var accent, var detail] ||
            !HexColor.TryParse(fabric, out var first) || !HexColor.TryParse(cabinet, out var second) ||
            !HexColor.TryParse(accent, out var third) || !HexColor.TryParse(detail, out var fourth))
        {
            return false;
        }

        palette = new(first, second, third, fourth);
        return true;
    }

    /// <summary>The four colors, in order: upholstery, cabinetry, accents and details.</summary>
    public IReadOnlyList<HexColor> Swatches => [Fabric, Cabinet, Accent, Detail];

    /// <summary>The four colors, comma-separated, as <see cref="TryRead"/> reads them.</summary>
    public string Write()
    {
        return string.Join(",", Swatches);
    }

    /// <summary>Match the guide's furniture colors. Uploaded products and architectural surfaces keep theirs.</summary>
    public HexColor For(PlanItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return item.ProductId.HasValue ? item.Color : item.Shape switch
        {
            ItemShape.Sofa or ItemShape.Bed or ItemShape.Rounded => Fabric,
            ItemShape.Box or ItemShape.WallBox or ItemShape.Table => Cabinet,
            ItemShape.Chair or ItemShape.Rug => Accent,
            ItemShape.Lamp or ItemShape.Picture or ItemShape.PendantLight or ItemShape.Chandelier => Detail,
            _ => item.Color,
        };
    }
}
