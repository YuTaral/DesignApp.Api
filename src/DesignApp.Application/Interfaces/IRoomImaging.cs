using DesignApp.Application.Objects;

namespace DesignApp.Application.Interfaces;

/// <summary>Prepares a room photo for the AI that reads it into a plan.</summary>
public interface IRoomImaging
{
    /// <summary>Makes the copy of a stored photo that the AI providers see.</summary>
    /// <param name="photo">The stored room photo (JPEG).</param>
    /// <returns>The photo scaled to at most <see cref="Constants.Analysis.MaxLongEdge"/>.</returns>
    AnalysisImage PrepareForAnalysis(Stream photo);
}
