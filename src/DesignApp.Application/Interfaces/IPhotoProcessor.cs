using DesignApp.Application.Objects;


namespace DesignApp.Application.Interfaces;

/// <summary>
/// Turns an uploaded file into the photo the app works with: a validated, upright sRGB JPEG,
/// no larger than <see cref="Constants.Photos.MaxLongEdge"/>, with all metadata (including GPS) removed.
/// </summary>
public interface IPhotoProcessor
{
    /// <summary>Validates and normalizes an uploaded file.</summary>
    /// <param name="upload">The uploaded file's bytes.</param>
    /// <param name="minShortEdge">The fewest pixels the shorter side may have.</param>
    /// <returns>The photo, or a failure saying why the file can't be used.</returns>
    Result<ProcessedPhoto> Process(Stream upload, int minShortEdge = Constants.Photos.MinShortEdge);
}
