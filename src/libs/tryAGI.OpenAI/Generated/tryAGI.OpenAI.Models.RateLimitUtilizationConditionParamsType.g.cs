
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: rate_limit_utilization
    /// </summary>
    public enum RateLimitUtilizationConditionParamsType
    {
        /// <summary>
        ///
        /// </summary>
        RateLimitUtilization,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RateLimitUtilizationConditionParamsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RateLimitUtilizationConditionParamsType value)
        {
            return value switch
            {
                RateLimitUtilizationConditionParamsType.RateLimitUtilization => "rate_limit_utilization",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RateLimitUtilizationConditionParamsType? ToEnum(string value)
        {
            return value switch
            {
                "rate_limit_utilization" => RateLimitUtilizationConditionParamsType.RateLimitUtilization,
                _ => null,
            };
        }
    }
}