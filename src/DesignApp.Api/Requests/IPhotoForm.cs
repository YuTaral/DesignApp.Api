namespace DesignApp.Api.Requests;

/// <summary>
/// The form fields every photo request of a built room shares (a view's photo and a 360-degree photo): the 3D view and
/// its masks as files, and the optional text fields that steer the AI. <c>PhotoFormReader</c> (in Helpers) checks them.
/// </summary>
internal interface IPhotoForm
{
    /// <summary>The room's 3D view (PNG).</summary>
    IFormFile Guide { get; }

    /// <summary>The optional file telling which object or surface each pixel shows (PNG, the id in its red channel).</summary>
    IFormFile? Masks { get; }

    /// <summary>The optional <c>style</c> form field: the photo's interior style.</summary>
    string? Style { get; }

    /// <summary>The optional <c>boxes</c> form field: a JSON list of each object's box in the 3D view.</summary>
    string? Boxes { get; }

    /// <summary>The optional <c>look</c> form field: <c>Exact</c> (when missing), <c>Realistic</c>, <c>Automatic</c> or <c>Render</c>.</summary>
    string? Look { get; }

    /// <summary>The optional <c>palette</c> form field: four comma-separated furniture colors in #RRGGBB format.</summary>
    string? Palette { get; }

    /// <summary>The optional <c>referenceBoxes</c> form field: a JSON list of each object's box in the run's first photo.</summary>
    string? ReferenceBoxes { get; }

    /// <summary>The optional <c>ai</c> form field: <c>Fake</c> or <c>Real</c> for this photo, instead of the plan's own.</summary>
    string? Ai { get; }
}
