
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: error_rate
    /// </summary>
    public enum ErrorRateMeasurementType
    {
        /// <summary>
        ///
        /// </summary>
        ErrorRate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ErrorRateMeasurementTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ErrorRateMeasurementType value)
        {
            return value switch
            {
                ErrorRateMeasurementType.ErrorRate => "error_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ErrorRateMeasurementType? ToEnum(string value)
        {
            return value switch
            {
                "error_rate" => ErrorRateMeasurementType.ErrorRate,
                _ => null,
            };
        }
    }
}