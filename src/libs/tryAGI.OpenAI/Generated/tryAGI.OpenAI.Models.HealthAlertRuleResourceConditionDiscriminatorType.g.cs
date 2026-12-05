
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum HealthAlertRuleResourceConditionDiscriminatorType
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
    public static class HealthAlertRuleResourceConditionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this HealthAlertRuleResourceConditionDiscriminatorType value)
        {
            return value switch
            {
                HealthAlertRuleResourceConditionDiscriminatorType.ErrorRate => "error_rate",
                HealthAlertRuleResourceConditionDiscriminatorType.PromptCacheHitRate => "prompt_cache_hit_rate",
                HealthAlertRuleResourceConditionDiscriminatorType.RateLimitUtilization => "rate_limit_utilization",
                HealthAlertRuleResourceConditionDiscriminatorType.ServiceTierFallbackRate => "service_tier_fallback_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static HealthAlertRuleResourceConditionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "error_rate" => HealthAlertRuleResourceConditionDiscriminatorType.ErrorRate,
                "prompt_cache_hit_rate" => HealthAlertRuleResourceConditionDiscriminatorType.PromptCacheHitRate,
                "rate_limit_utilization" => HealthAlertRuleResourceConditionDiscriminatorType.RateLimitUtilization,
                "service_tier_fallback_rate" => HealthAlertRuleResourceConditionDiscriminatorType.ServiceTierFallbackRate,
                _ => null,
            };
        }
    }
}