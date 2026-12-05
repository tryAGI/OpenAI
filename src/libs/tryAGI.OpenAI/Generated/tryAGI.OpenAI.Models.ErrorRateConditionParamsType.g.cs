
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: error_rate
    /// </summary>
    public enum ErrorRateConditionParamsType
    {
        /// <summary>
        ///
        /// </summary>
        ErrorRate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ErrorRateConditionParamsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ErrorRateConditionParamsType value)
        {
            return value switch
            {
                ErrorRateConditionParamsType.ErrorRate => "error_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ErrorRateConditionParamsType? ToEnum(string value)
        {
            return value switch
            {
                "error_rate" => ErrorRateConditionParamsType.ErrorRate,
                _ => null,
            };
        }
    }
}