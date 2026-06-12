using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SaaS.CompanyHub_API.Exceptions;

namespace SaaS.CompanyHub_API.Middleware;

/// <summary>
/// Centralized exception handler that intercepts all unhandled exceptions,
/// logs them, and returns a standardized Problem Details JSON response.
/// Registered via AddExceptionHandler&lt;GlobalExceptionHandler&gt;() in Program.cs.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(
            exception,
            "Unhandled exception on {Method} {Path}: {Message}",
            httpContext.Request.Method,
            httpContext.Request.Path,
            exception.Message);

        var (statusCode, title, type) = exception switch
        {
            ResourceNotFoundException => (
                StatusCodes.Status404NotFound,
                exception.Message,
                "https://tools.ietf.org/html/rfc7231#section-6.5.4"),
            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred. Please try again later.",
                "https://tools.ietf.org/html/rfc7231#section-6.6.1")
        };

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Type = type,
                Instance = httpContext.Request.Path
            },
            cancellationToken);

        return true;
    }
}
