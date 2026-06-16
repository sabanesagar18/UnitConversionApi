using Models;
using DTOS;
using UnitConversion.Business.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc;

namespace UnitConversion.Business
{
    // Generic service responsible for unit conversion logic
    public class UnitConversionService<T> : IUnitConversionService<T>
    {
        // Main method to perform unit conversion
        public async Task<UnitConversionResponse> GetConversion(UnitConversionRequest unit)
        {
            try
            {
                // Create a new request object to ensure immutability of input
                UnitConversionRequest unitConversionRequest = new UnitConversionRequest()
                {
                    category = unit.category,
                    fromUnit = unit.fromUnit,
                    toUnit = unit.toUnit,
                    value = unit.value
                };

                // Validate if category exists in predefined constants
                bool valid = UnitDefinitionConstants.IsValidCategory(unitConversionRequest.category);

                // Validate if the "fromUnit" belongs to the given category
                valid = valid && UnitDefinitionConstants.IsValidUnit(
                    unitConversionRequest.category,
                    unitConversionRequest.fromUnit
                );

                // If validation fails, stop execution and throw an exception
                if (!valid)
                {
                    throw new InvalidUnitConversionException("Invalid category or unit");
                }

                // Get conversion factor for source unit (relative to base unit)
                double FromunitFactor =
                    UnitDefinitionConstants.GetFactor(
                        unitConversionRequest.category,
                        unitConversionRequest.fromUnit
                    );

                // Get conversion factor for target unit (relative to base unit)
                double ToUnitFactor =
                    UnitDefinitionConstants.GetFactor(
                        unitConversionRequest.category,
                        unitConversionRequest.toUnit
                    );

                // Conversion formula:
                // Step 1: convert input to base unit
                // Step 2: convert base unit to target unit
                double ConvertedValue =
                    (unitConversionRequest.value * FromunitFactor) / ToUnitFactor;

                // Prepare response object
                UnitConversionResponse unitConversionResponse = new UnitConversionResponse()
                {
                    fromUnit = unit.fromUnit,
                    toUnit = unit.toUnit,
                    value = unit.value,
                    convertedValue = ConvertedValue
                };

                // Return final converted result
                return unitConversionResponse;
            }
            catch (InvalidUnitConversionException ex)
            {
                throw new InvalidUnitConversionException();
            }
        }
    }
}