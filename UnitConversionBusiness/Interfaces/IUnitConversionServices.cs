using DTOS;

namespace UnitConversionBusiness.Interfaces
{
    /// <summary>
    /// Contract for unit conversion operations.
    /// </summary>
    public interface IUnitConversionService
    {
        /// <summary>
        /// Converts a value from one unit to another.
        /// </summary>
        /// <param name="request">The conversion request.</param>
        /// <returns>The conversion result.</returns>
        Task<UnitConversionResponse> ConvertAsync(UnitConversionRequest request);
    }
}
