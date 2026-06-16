namespace DTOS
{
    /// <summary>
    /// Response model containing the conversion result.
    /// </summary>
    public class UnitConversionResponse
    {
        /// <summary>
        /// The category of units used for conversion.
        /// </summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Source unit that was converted from.
        /// </summary>
        public string FromUnit { get; set; } = string.Empty;

        /// <summary>
        /// Target unit that was converted to.
        /// </summary>
        public string ToUnit { get; set; } = string.Empty;

        /// <summary>
        /// Original input value.
        /// </summary>
        public double OriginalValue { get; set; }

        /// <summary>
        /// Converted value in the target unit.
        /// </summary>
        public double ConvertedValue { get; set; }

        /// <summary>
        /// Human-readable conversion formula (e.g., "1 meter = 0.001 kilometers").
        /// </summary>
        public string Formula { get; set; } = string.Empty;
    }
}
