using DTOS;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace UnitConversionApi.Filters
{
    /// <summary>
    /// Action filter that validates model state before action execution.
    /// Returns a standardized 400 Bad Request response with validation errors
    /// if the model state is invalid.
    /// </summary>
    public class ModelValidationFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .SelectMany(x => x.Value!.Errors.Select(e => 
                        string.IsNullOrEmpty(e.ErrorMessage) 
                            ? $"Invalid value for '{x.Key}'" 
                            : e.ErrorMessage))
                    .ToList();

                var response = new ApiResponse<object>
                {
                    Success = false,
                    StatusCode = 400,
                    Message = "Validation failed. Please check your input.",
                    Errors = errors,
                    TraceId = context.HttpContext.TraceIdentifier,
                    Timestamp = DateTime.UtcNow
                };

                context.Result = new BadRequestObjectResult(response);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // No post-processing required
        }
    }
}
