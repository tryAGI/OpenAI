
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum HealthAlertResourceMeasurementDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        ErrorRate,
        /// <summary>
        ///
        /// </summary>
        PromptCacheHitRate,
        /// <summary>
        ///
        /// </summary>
        RateLimitUtilization,
        /// <summary>
        ///
        /// </summary>
        ServiceTierFallbackRate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class HealthAlertResourceMeasurementDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this HealthAlertResourceMeasurementDiscriminatorType value)
        {
            return value switch
            {
                HealthAlertResourceMeasurementDiscriminatorType.ErrorRate => "error_rate",
                HealthAlertResourceMeasurementDiscriminatorType.PromptCacheHitRate => "prompt_cache_hit_rate",
                HealthAlertResourceMeasurementDiscriminatorType.RateLimitUtilization => "rate_limit_utilization",
                HealthAlertResourceMeasurementDiscriminatorType.ServiceTierFallbackRate => "service_tier_fallback_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static HealthAlertResourceMeasurementDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "error_rate" => HealthAlertResourceMeasurementDiscriminatorType.ErrorRate,
                "prompt_cache_hit_rate" => HealthAlertResourceMeasurementDiscriminatorType.PromptCacheHitRate,
                "rate_limit_utilization" => HealthAlertResourceMeasurementDiscriminatorType.RateLimitUtilization,
                "service_tier_fallback_rate" => HealthAlertResourceMeasurementDiscriminatorType.ServiceTierFallbackRate,
                _ => null,
            };
        }
    }
}