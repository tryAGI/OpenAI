
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: rate_limit_utilization
    /// </summary>
    public enum RateLimitUtilizationMeasurementType
    {
        /// <summary>
        ///
        /// </summary>
        RateLimitUtilization,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RateLimitUtilizationMeasurementTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RateLimitUtilizationMeasurementType value)
        {
            return value switch
            {
                RateLimitUtilizationMeasurementType.RateLimitUtilization => "rate_limit_utilization",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RateLimitUtilizationMeasurementType? ToEnum(string value)
        {
            return value switch
            {
                "rate_limit_utilization" => RateLimitUtilizationMeasurementType.RateLimitUtilization,
                _ => null,
            };
        }
    }
}