using Microsoft.AspNetCore.Diagnostics;
using Orders.API.Exceptions;

namespace Orders.API.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not CatalogUnavailableException)
            return false;   // let ASP.NET handle everything else as a normal 500

        _logger.LogWarning("Catalog unavailable: {Reason}",
            exception.InnerException?.GetType().Name);

        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        context.Response.Headers.RetryAfter = "15";
        await context.Response.WriteAsJsonAsync(
            new { error = "Product service is temporarily unavailable. Please try again shortly." },
            cancellationToken);
        return true;
    }
}