using Models;
using DTOS;
using UnitConversionBusiness.Interfaces;

namespace UnitConversionBusiness
{
    /// <summary>
    /// Service responsible for performing unit conversion calculations.
    /// Supports factor-based conversions for most units and formula-based
    /// conversions for temperature.
    /// </summary>
    public class UnitConversionService : IUnitConversionService
    {
        /// <summary>
        /// Converts a value from one unit to another within the same category.
        /// </summary>
        /// <param name="request">The conversion request containing category, units, and value.</param>
        /// <returns>Response containing the converted value and conversion details.</returns>
        /// <exception cref="InvalidUnitConversionException">
        /// Thrown when category or unit is not supported.
        /// </exception>
        public Task<UnitConversionResponse> ConvertAsync(UnitConversionRequest request)
        {
            ValidateRequest(request);

            double convertedValue = CalculateConversion(
                request.Category,
                request.FromUnit,
                request.ToUnit,
                request.Value);

            var response = new UnitConversionResponse
            {
                Category = request.Category,
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit,
                OriginalValue = request.Value,
                ConvertedValue = Math.Round(convertedValue, 6),
                Formula = GenerateFormula(request.FromUnit, request.ToUnit, request.Value, convertedValue)
            };

            return Task.FromResult(response);
        }

        /// <summary>
        /// Validates that the category and both units are supported.
        /// </summary>
        private void ValidateRequest(UnitConversionRequest request)
        {
            if (!UnitDefinitionConstants.IsValidCategory(request.Category))
            {
                throw new InvalidUnitConversionException(
                    $"Category '{request.Category}' is not supported. " +
                    $"Supported categories: {string.Join(", ", UnitDefinitionConstants.GetAllCategories())}");
            }

            if (!UnitDefinitionConstants.IsValidUnit(request.Category, request.FromUnit))
            {
                throw new InvalidUnitConversionException(
                    $"Unit '{request.FromUnit}' is not valid for category '{request.Category}'.");
            }

            if (!UnitDefinitionConstants.IsValidUnit(request.Category, request.ToUnit))
            {
                throw new InvalidUnitConversionException(
                    $"Unit '{request.ToUnit}' is not valid for category '{request.Category}'.");
            }
        }

        /// <summary>
        /// Performs the actual conversion calculation.
        /// Uses formula-based conversion for temperature, factor-based for all others.
        /// </summary>
        private double CalculateConversion(string category, string fromUnit, string toUnit, double value)
        {
            if (UnitDefinitionConstants.IsTemperatureCategory(category))
            {
                return UnitDefinitionConstants.ConvertTemperature(fromUnit, toUnit, value);
            }

            double fromFactor = UnitDefinitionConstants.GetFactor(category, fromUnit);
            double toFactor = UnitDefinitionConstants.GetFactor(category, toUnit);

            return (value * fromFactor) / toFactor;
        }

        /// <summary>
        /// Generates a human-readable formula string for the conversion.
        /// </summary>
        private string GenerateFormula(string fromUnit, string toUnit, double originalValue, double convertedValue)
        {
            return $"{originalValue} {fromUnit} = {Math.Round(convertedValue, 6)} {toUnit}";
        }
    }
}