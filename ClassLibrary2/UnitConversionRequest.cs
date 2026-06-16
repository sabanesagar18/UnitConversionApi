using System.ComponentModel.DataAnnotations;

namespace DTOS
{
    /// <summary>
    /// Request model for unit conversion operations.
    /// </summary>
    public class UnitConversionRequest
    {
        /// <summary>
        /// Category of units (e.g., length, weight, temperature).
        /// </summary>
        [Required(ErrorMessage = "Category is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Category must be between 2 and 50 characters.")]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Source unit to convert from.
        /// </summary>
        [Required(ErrorMessage = "FromUnit is required.")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "FromUnit must be between 1 and 50 characters.")]
        public string FromUnit { get; set; } = string.Empty;

        /// <summary>
        /// Target unit to convert to.
        /// </summary>
        [Required(ErrorMessage = "ToUnit is required.")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "ToUnit must be between 1 and 50 characters.")]
        public string ToUnit { get; set; } = string.Empty;

        /// <summary>
        /// Numeric value to be converted.
        /// </summary>
        [Required(ErrorMessage = "Value is required.")]
        public double Value { get; set; }
    }
}
