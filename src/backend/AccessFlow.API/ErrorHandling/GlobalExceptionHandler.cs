using System.Security;
using AccessFlow.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AccessFlow.API.ErrorHandling;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title, detail, logLevel) = exception switch
        {
            DomainRuleViolationException domainException => (StatusCodes.Status400BadRequest, "Request failed", domainException.Message, LogLevel.Warning),
            SecurityException => (StatusCodes.Status403Forbidden, "Forbidden", "The current user is not allowed to perform this action.", LogLevel.Warning),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized", "Authentication is required for this operation.", LogLevel.Warning),
            _ => (StatusCodes.Status500InternalServerError, "Server error", "An unexpected error occurred.", LogLevel.Error)
        };

        logger.Log(
            logLevel,
            exception,
            "HTTP {Method} {Path} failed with status {StatusCode}. TraceId: {TraceId}",
            httpContext.Request.Method,
            httpContext.Request.Path.Value,
            statusCode,
            httpContext.TraceIdentifier);

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Extensions =
            {
                ["traceId"] = httpContext.TraceIdentifier
            }
        }, cancellationToken);

        return true;
    }
}
