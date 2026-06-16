namespace DTOS
{
    /// <summary>
    /// Standard API response wrapper for consistent response format across all endpoints.
    /// </summary>
    /// <typeparam name="T">Type of data returned in the response.</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Indicates whether the request was successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// HTTP status code of the response.
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Human-readable message describing the result.
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// The actual data payload (null on error).
        /// </summary>
        public T? Data { get; set; }

        /// <summary>
        /// List of validation or error details (null on success).
        /// </summary>
        public List<string>? Errors { get; set; }

        /// <summary>
        /// Unique identifier for request tracing.
        /// </summary>
        public string TraceId { get; set; } = string.Empty;

        /// <summary>
        /// UTC timestamp when the response was generated.
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Creates a successful response.
        /// </summary>
        public static ApiResponse<T> SuccessResponse(T data, string message = "Request completed successfully")
        {
            return new ApiResponse<T>
            {
                Success = true,
                StatusCode = 200,
                Message = message,
                Data = data
            };
        }

        /// <summary>
        /// Creates a failure response.
        /// </summary>
        public static ApiResponse<T> FailureResponse(int statusCode, string message, List<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                StatusCode = statusCode,
                Message = message,
                Errors = errors
            };
        }
    }
}
