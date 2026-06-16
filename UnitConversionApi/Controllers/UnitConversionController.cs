using DTOS;
using Microsoft.AspNetCore.Mvc;
using Models;
using UnitConversionBusiness.Interfaces;

namespace UnitConversionApi.Controllers
{
    /// <summary>
    /// API endpoints for unit conversion operations.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UnitConversionController : ControllerBase
    {
        private readonly ILogger<UnitConversionController> _logger;
        private readonly IUnitConversionService _unitConversionService;

        public UnitConversionController(
            ILogger<UnitConversionController> logger,
            IUnitConversionService unitConversionService)
        {
            _logger = logger;
            _unitConversionService = unitConversionService;
        }

        /// <summary>
        /// Converts a value from one unit to another within a specified category.
        /// </summary>
        /// <param name="category">Category of conversion (e.g., length, weight, temperature).</param>
        /// <param name="fromUnit">Source unit to convert from.</param>
        /// <param name="toUnit">Target unit to convert to.</param>
        /// <param name="value">Numeric value to be converted.</param>
        /// <returns>Conversion result with original and converted values.</returns>
        [HttpGet("convert")]
        [ProducesResponseType(typeof(ApiResponse<UnitConversionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Convert(
            [FromQuery] string category,
            [FromQuery] string fromUnit,
            [FromQuery] string toUnit,
            [FromQuery] double value)
        {
            _logger.LogInformation(
                "Conversion requested: {Value} {FromUnit} to {ToUnit} in category {Category}",
                value, fromUnit, toUnit, category);

            var request = new UnitConversionRequest
            {
                Category = category,
                FromUnit = fromUnit,
                ToUnit = toUnit,
                Value = value
            };

            var result = await _unitConversionService.ConvertAsync(request);

            var response = ApiResponse<UnitConversionResponse>.SuccessResponse(
                result,
                "Conversion completed successfully.");
            response.TraceId = HttpContext.TraceIdentifier;

            return Ok(response);
        }

        /// <summary>
        /// Gets all supported unit categories.
        /// </summary>
        /// <returns>List of available categories.</returns>
        [HttpGet("categories")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<string>>), StatusCodes.Status200OK)]
        public IActionResult GetCategories()
        {
            var categories = UnitDefinitionConstants.GetAllCategories();

            var response = ApiResponse<IEnumerable<string>>.SuccessResponse(
                categories,
                "Categories retrieved successfully.");
            response.TraceId = HttpContext.TraceIdentifier;

            return Ok(response);
        }

        /// <summary>
        /// Gets all supported units for a specific category.
        /// </summary>
        /// <param name="category">The category to get units for.</param>
        /// <returns>List of available units in the category.</returns>
        [HttpGet("categories/{category}/units")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<string>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public IActionResult GetUnitsForCategory(string category)
        {
            if (!UnitDefinitionConstants.IsValidCategory(category))
            {
                var errorResponse = ApiResponse<object>.FailureResponse(
                    400,
                    $"Category '{category}' is not supported.",
                    new List<string> { $"Supported categories: {string.Join(", ", UnitDefinitionConstants.GetAllCategories())}" });
                errorResponse.TraceId = HttpContext.TraceIdentifier;

                return BadRequest(errorResponse);
            }

            var units = UnitDefinitionConstants.GetUnitsForCategory(category);

            var response = ApiResponse<IEnumerable<string>>.SuccessResponse(
                units,
                $"Units for category '{category}' retrieved successfully.");
            response.TraceId = HttpContext.TraceIdentifier;

            return Ok(response);
        }
    }
}