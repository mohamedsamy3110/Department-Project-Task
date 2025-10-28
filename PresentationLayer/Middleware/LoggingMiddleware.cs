using System.Diagnostics;

namespace PresentationLayer.Middleware;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation($"Request: {context.Request.Method} {context.Request.Path}");

        // Add response time header before response starts
        context.Response.OnStarting(() =>
        {
            var elapsed = stopwatch.ElapsedMilliseconds;
            if (!context.Response.Headers.ContainsKey("X-Response-Time"))
            {
                context.Response.Headers.TryAdd("X-Response-Time", $"{elapsed}ms");
            }
            return Task.CompletedTask;
        });

        await _next(context);

        stopwatch.Stop();
        _logger.LogInformation($"Response: {context.Response.StatusCode} - Time: {stopwatch.ElapsedMilliseconds}ms");
    }
}
