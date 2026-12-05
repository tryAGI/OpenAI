
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateHealthAlertRuleBodyConditionDiscriminatorType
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
    public static class UpdateHealthAlertRuleBodyConditionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateHealthAlertRuleBodyConditionDiscriminatorType value)
        {
            return value switch
            {
                UpdateHealthAlertRuleBodyConditionDiscriminatorType.ErrorRate => "error_rate",
                UpdateHealthAlertRuleBodyConditionDiscriminatorType.PromptCacheHitRate => "prompt_cache_hit_rate",
                UpdateHealthAlertRuleBodyConditionDiscriminatorType.RateLimitUtilization => "rate_limit_utilization",
                UpdateHealthAlertRuleBodyConditionDiscriminatorType.ServiceTierFallbackRate => "service_tier_fallback_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateHealthAlertRuleBodyConditionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "error_rate" => UpdateHealthAlertRuleBodyConditionDiscriminatorType.ErrorRate,
                "prompt_cache_hit_rate" => UpdateHealthAlertRuleBodyConditionDiscriminatorType.PromptCacheHitRate,
                "rate_limit_utilization" => UpdateHealthAlertRuleBodyConditionDiscriminatorType.RateLimitUtilization,
                "service_tier_fallback_rate" => UpdateHealthAlertRuleBodyConditionDiscriminatorType.ServiceTierFallbackRate,
                _ => null,
            };
        }
    }
}