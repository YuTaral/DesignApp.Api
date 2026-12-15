using System.Security.Claims;
using DesignApp.Application.Interfaces;
using DesignApp.Domain.Entities;
using DesignApp.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using static DesignApp.Domain.Constants;

namespace DesignApp.Api.Middleware;

/// <summary>
/// The first global exception handler: writes every exception a request threw into the system log table, then lets the
/// next handler answer (<see cref="UserErrorExceptionHandler"/> for the request's own mistakes, else the default 500).
/// An exception the client caused (a broken rule, a bad body, a conflicting change) is a warning, anything else an
/// error. A request the client cancelled is not logged.
/// </summary>
/// <param name="log">The system log.</param>
/// <param name="clock">Gives the time of the entry.</param>
internal sealed class SystemLogExceptionHandler(ISystemLog log, TimeProvider clock) : IExceptionHandler
{
    /// <summary>Records the exception; never handles it.</summary>
    /// <param name="httpContext">The failed request.</param>
    /// <param name="exception">What was thrown.</param>
    /// <param name="cancellationToken">Cancelled when the client disconnects (the entry is still written).</param>
    /// <returns>Always <c>false</c>, so the next handler writes the response.</returns>
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            return false;
        }

        var (level, status) = exception switch
        {
            DomainException => (SystemLogLevel.Warning, StatusCodes.Status400BadRequest),
            BadHttpRequestException e => (SystemLogLevel.Warning, e.StatusCode),
            DbUpdateConcurrencyException => (SystemLogLevel.Warning, StatusCodes.Status409Conflict),
            _ => (SystemLogLevel.Error, StatusCodes.Status500InternalServerError),
        };
        var user = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        var entry = SystemLog.Create(
            level, exception.GetType().FullName ?? exception.GetType().Name, exception.Message, exception.ToString(),
            httpContext.Request.Method, httpContext.Request.Path.Value ?? "", status, user, httpContext.TraceIdentifier, clock.GetUtcNow());

        // Not the request's token: the entry is wanted even when the client has gone.
        await log.WriteAsync(entry, CancellationToken.None);

        return false;
    }
}
