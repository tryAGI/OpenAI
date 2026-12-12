
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: error_rate
    /// </summary>
    public enum ErrorRateConditionType
    {
        /// <summary>
        ///
        /// </summary>
        ErrorRate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ErrorRateConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ErrorRateConditionType value)
        {
            return value switch
            {
                ErrorRateConditionType.ErrorRate => "error_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ErrorRateConditionType? ToEnum(string value)
        {
            return value switch
            {
                "error_rate" => ErrorRateConditionType.ErrorRate,
                _ => null,
            };
        }
    }
}