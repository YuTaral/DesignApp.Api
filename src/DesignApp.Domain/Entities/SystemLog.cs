using static DesignApp.Domain.Constants;

namespace DesignApp.Domain.Entities;

/// <summary>One entry of the system log: an exception the API caught for a request, kept so problems can be looked up later.</summary>
public sealed class SystemLog
{
    /// <summary>The entry's id (a time-ordered UUID v7).</summary>
    public Guid Id { get; private set; }
    /// <summary>When it happened.</summary>
    public DateTimeOffset CreatedAt { get; private set; }
    /// <summary>How serious it is.</summary>
    public SystemLogLevel Level { get; private set; }
    /// <summary>The exception's type name.</summary>
    public string Source { get; private set; } = "";
    /// <summary>The exception's message.</summary>
    public string Message { get; private set; } = "";
    /// <summary>The exception with its inner exceptions and stack trace.</summary>
    public string Details { get; private set; } = "";
    /// <summary>The request's HTTP method.</summary>
    public string Method { get; private set; } = "";
    /// <summary>The request's path (without the query, which may hold personal text).</summary>
    public string Path { get; private set; } = "";
    /// <summary>The HTTP status the client got.</summary>
    public int StatusCode { get; private set; }
    /// <summary>The signed-in account, or <c>null</c> for a guest or a job without a request.</summary>
    public string? UserId { get; private set; }
    /// <summary>The request's trace id, to find its other log lines.</summary>
    public string TraceId { get; private set; } = "";

    private SystemLog() { } // for EF Core

    /// <summary>A new entry. Text longer than its limit is cut, never refused: logging must not fail.</summary>
    /// <param name="level">How serious it is.</param>
    /// <param name="source">The exception's type name.</param>
    /// <param name="message">The exception's message.</param>
    /// <param name="details">The exception as text, with its stack trace.</param>
    /// <param name="method">The request's HTTP method.</param>
    /// <param name="path">The request's path.</param>
    /// <param name="statusCode">The HTTP status the client got.</param>
    /// <param name="userId">The signed-in account, if any.</param>
    /// <param name="traceId">The request's trace id.</param>
    /// <param name="now">When it happened.</param>
    public static SystemLog Create(
        SystemLogLevel level, string source, string message, string details, string method, string path, int statusCode, string? userId, string traceId, DateTimeOffset now)
    {
        return new SystemLog
        {
            Id = Guid.CreateVersion7(now),
            CreatedAt = now,
            Level = level,
            Source = Cut(source, SystemLogs.MaxSourceLength),
            Message = Cut(message, SystemLogs.MaxMessageLength),
            Details = Cut(details, SystemLogs.MaxDetailsLength),
            Method = Cut(method, SystemLogs.MaxShortLength),
            Path = Cut(path, SystemLogs.MaxPathLength),
            StatusCode = statusCode,
            UserId = userId is null ? null : Cut(userId, SystemLogs.MaxUserIdLength),
            TraceId = Cut(traceId, SystemLogs.MaxShortLength),
        };
    }

    private static string Cut(string? text, int length)
    {
        var value = text ?? "";

        return value.Length <= length ? value : value[..length];
    }
}
