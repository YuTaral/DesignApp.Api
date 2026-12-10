namespace DesignApp.Application.Objects;

/// <summary>The cropped product reference image and the target layout with source positions remapped to it.</summary>
/// <param name="Image">The cropped reference image encoded as PNG.</param>
/// <param name="Layout">The current view's boxes. Source boxes address the sheet.</param>
public sealed record ProductReferenceSheet(byte[] Image, IReadOnlyList<LayoutBox> Layout);
