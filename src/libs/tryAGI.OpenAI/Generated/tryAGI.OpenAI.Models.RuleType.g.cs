
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum RuleType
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
    public static class RuleTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RuleType value)
        {
            return value switch
            {
                RuleType.ErrorRate => "error_rate",
                RuleType.PromptCacheHitRate => "prompt_cache_hit_rate",
                RuleType.RateLimitUtilization => "rate_limit_utilization",
                RuleType.ServiceTierFallbackRate => "service_tier_fallback_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RuleType? ToEnum(string value)
        {
            return value switch
            {
                "error_rate" => RuleType.ErrorRate,
                "prompt_cache_hit_rate" => RuleType.PromptCacheHitRate,
                "rate_limit_utilization" => RuleType.RateLimitUtilization,
                "service_tier_fallback_rate" => RuleType.ServiceTierFallbackRate,
                _ => null,
            };
        }
    }
}