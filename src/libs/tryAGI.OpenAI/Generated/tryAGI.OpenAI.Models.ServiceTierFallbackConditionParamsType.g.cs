
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: service_tier_fallback_rate
    /// </summary>
    public enum ServiceTierFallbackConditionParamsType
    {
        /// <summary>
        ///
        /// </summary>
        ServiceTierFallbackRate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ServiceTierFallbackConditionParamsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ServiceTierFallbackConditionParamsType value)
        {
            return value switch
            {
                ServiceTierFallbackConditionParamsType.ServiceTierFallbackRate => "service_tier_fallback_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ServiceTierFallbackConditionParamsType? ToEnum(string value)
        {
            return value switch
            {
                "service_tier_fallback_rate" => ServiceTierFallbackConditionParamsType.ServiceTierFallbackRate,
                _ => null,
            };
        }
    }
}