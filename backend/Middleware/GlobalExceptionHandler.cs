using Microsoft.AspNetCore.Diagnostics;

namespace ECommerce.Api.Middleware;

/// <summary>
/// Catches any unhandled exceptions across Controllers, Services, and Repositories,
/// logs the full technical error on the server, and returns a clean JSON response to the client.
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken ct)
    {
        _logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);

        var (statusCode, message) = exception switch
        {
            OperationCanceledException => (499, "The request was cancelled."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected server error occurred. Please try again.")
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(new { message }, ct);

        return true;
    }
}
