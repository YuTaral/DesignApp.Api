using DesignApp.Domain.Entities;

namespace DesignApp.Application.Interfaces;

/// <summary>Port: the system log, a table of the exceptions the API caught. Writing never throws.</summary>
public interface ISystemLog
{
    /// <summary>Adds an entry. A failure to write is reported to the normal logger and swallowed, so logging can't break a request.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="cancellationToken">Cancels the write.</param>
    Task WriteAsync(SystemLog entry, CancellationToken cancellationToken);

    /// <summary>Deletes the entries older than the retention time.</summary>
    /// <param name="before">Entries made before this moment are deleted.</param>
    /// <param name="cancellationToken">Cancels the work.</param>
    /// <returns>How many were deleted.</returns>
    Task<int> DeleteOlderThanAsync(DateTimeOffset before, CancellationToken cancellationToken);
}
