using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace UnitConversionApi.Filters
{
    /// <summary>
    /// Action filter that logs request details and execution time for monitoring
    /// and performance analysis. Useful for identifying slow endpoints.
    /// </summary>
    public class RequestLoggingFilter : IActionFilter
    {
        private readonly ILogger<RequestLoggingFilter> _logger;
        private Stopwatch? _stopwatch;

        public RequestLoggingFilter(ILogger<RequestLoggingFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "Request started: {Method} {Path} | TraceId: {TraceId}",
                context.HttpContext.Request.Method,
                context.HttpContext.Request.Path,
                context.HttpContext.TraceIdentifier);
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch?.Stop();

            var statusCode = context.HttpContext.Response.StatusCode;
            var elapsed = _stopwatch?.ElapsedMilliseconds ?? 0;

            if (elapsed > 1000)
            {
                _logger.LogWarning(
                    "Slow request: {Method} {Path} completed in {ElapsedMs}ms | Status: {StatusCode}",
                    context.HttpContext.Request.Method,
                    context.HttpContext.Request.Path,
                    elapsed,
                    statusCode);
            }
            else
            {
                _logger.LogInformation(
                    "Request completed: {Method} {Path} in {ElapsedMs}ms | Status: {StatusCode}",
                    context.HttpContext.Request.Method,
                    context.HttpContext.Request.Path,
                    elapsed,
                    statusCode);
            }
        }
    }
}
