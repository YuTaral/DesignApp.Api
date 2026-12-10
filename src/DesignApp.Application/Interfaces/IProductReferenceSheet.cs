using DesignApp.Application.Objects;

namespace DesignApp.Application.Interfaces;

/// <summary>Extracts usable product crops from the first photo without sending its room layout.</summary>
public interface IProductReferenceSheet
{
    /// <summary>Packs eligible crops into a contact sheet with their normalized positions.</summary>
    /// <param name="photo">The first photo in the run.</param>
    /// <param name="target">The new view's layout, with source boxes assigned by product identity.</param>
    /// <param name="source">The visible object boxes of the first view, including objects absent from the target.</param>
    /// <returns>The sheet and remapped target, or null when no reliable crop can be made.</returns>
    ProductReferenceSheet? Build(byte[] photo, IReadOnlyList<LayoutBox> target, IReadOnlyList<ItemBox> source);

    /// <summary>Packs marked product images without including any previous room photo.</summary>
    /// <param name="images">The product crops indexed by their target layout position.</param>
    /// <param name="target">The layout for this view.</param>
    /// <returns>The sheet and remapped target, or null when no product images are available.</returns>
    ProductReferenceSheet? BuildUploads(IReadOnlyDictionary<int, byte[]> images, IReadOnlyList<LayoutBox> target);
}
