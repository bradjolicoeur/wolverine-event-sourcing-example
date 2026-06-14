using Microsoft.AspNetCore.Mvc;

namespace OrderManagement.Api.Infrastructure;

/// <summary>
/// Global HTTP exception middleware — applied to every Wolverine HTTP endpoint.
/// Wolverine code-generates the try/catch blocks at startup from the OnException
/// methods below, so there is zero runtime overhead.
///
/// Registered via: app.MapWolverineEndpoints(opts => opts.AddMiddleware(typeof(HttpExceptionMiddleware)))
/// </summary>
public static class HttpExceptionMiddleware
{
    /// <summary>
    /// Business rule violations (wrong state transition, invariant broken).
    /// Returns 422 Unprocessable Entity with the domain exception message.
    /// </summary>
    public static ProblemDetails OnException(
        InvalidOperationException ex,
        ILogger logger)
    {
        logger.LogWarning(ex, "Business rule violation: {Message}", ex.Message);

        return new ProblemDetails
        {
            Status = StatusCodes.Status422UnprocessableEntity,
            Title = "Business rule violation",
            Detail = ex.Message
        };
    }

    /// <summary>
    /// Bad input — missing or invalid argument values.
    /// Returns 400 Bad Request with the exception message.
    /// </summary>
    public static ProblemDetails OnException(
        ArgumentException ex,
        ILogger logger)
    {
        logger.LogWarning(ex, "Invalid argument: {Message}", ex.Message);

        return new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Invalid request",
            Detail = ex.Message
        };
    }
}
