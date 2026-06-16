using DTOS;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using UnitConversionBusiness;

namespace UnitConversionApi.Filters
{
    /// <summary>
    /// Global exception filter that catches all unhandled exceptions and returns
    /// a standardized API response. Prevents sensitive error details from leaking
    /// to clients in production environments.
    /// </summary>
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;
        private readonly IHostEnvironment _environment;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger, IHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        public void OnException(ExceptionContext context)
        {
            var traceId = context.HttpContext.TraceIdentifier;

            _logger.LogError(
                context.Exception,
                "Unhandled exception occurred. TraceId: {TraceId}, Path: {Path}",
                traceId,
                context.HttpContext.Request.Path);

            var response = context.Exception switch
            {
                InvalidUnitConversionException ex => CreateResponse(400, ex.Message, traceId),
                ArgumentException ex => CreateResponse(400, ex.Message, traceId),
                KeyNotFoundException ex => CreateResponse(404, ex.Message, traceId),
                UnauthorizedAccessException => CreateResponse(401, "Unauthorized access.", traceId),
                _ => CreateResponse(500, GetErrorMessage(context.Exception), traceId)
            };

            context.Result = new ObjectResult(response)
            {
                StatusCode = response.StatusCode
            };

            context.ExceptionHandled = true;
        }

        private ApiResponse<object> CreateResponse(int statusCode, string message, string traceId)
        {
            return new ApiResponse<object>
            {
                Success = false,
                StatusCode = statusCode,
                Message = message,
                TraceId = traceId,
                Timestamp = DateTime.UtcNow
            };
        }

        private string GetErrorMessage(Exception exception)
        {
            // In development, return actual exception message for debugging
            // In production, return generic message to prevent information disclosure
            return _environment.IsDevelopment()
                ? exception.Message
                : "An unexpected error occurred. Please try again later.";
        }
    }
}
