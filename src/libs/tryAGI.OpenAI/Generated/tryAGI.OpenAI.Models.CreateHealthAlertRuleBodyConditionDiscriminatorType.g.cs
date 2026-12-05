
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateHealthAlertRuleBodyConditionDiscriminatorType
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
    public static class CreateHealthAlertRuleBodyConditionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateHealthAlertRuleBodyConditionDiscriminatorType value)
        {
            return value switch
            {
                CreateHealthAlertRuleBodyConditionDiscriminatorType.ErrorRate => "error_rate",
                CreateHealthAlertRuleBodyConditionDiscriminatorType.PromptCacheHitRate => "prompt_cache_hit_rate",
                CreateHealthAlertRuleBodyConditionDiscriminatorType.RateLimitUtilization => "rate_limit_utilization",
                CreateHealthAlertRuleBodyConditionDiscriminatorType.ServiceTierFallbackRate => "service_tier_fallback_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateHealthAlertRuleBodyConditionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "error_rate" => CreateHealthAlertRuleBodyConditionDiscriminatorType.ErrorRate,
                "prompt_cache_hit_rate" => CreateHealthAlertRuleBodyConditionDiscriminatorType.PromptCacheHitRate,
                "rate_limit_utilization" => CreateHealthAlertRuleBodyConditionDiscriminatorType.RateLimitUtilization,
                "service_tier_fallback_rate" => CreateHealthAlertRuleBodyConditionDiscriminatorType.ServiceTierFallbackRate,
                _ => null,
            };
        }
    }
}