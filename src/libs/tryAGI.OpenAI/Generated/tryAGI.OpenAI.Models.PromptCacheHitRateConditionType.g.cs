
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: prompt_cache_hit_rate
    /// </summary>
    public enum PromptCacheHitRateConditionType
    {
        /// <summary>
        ///
        /// </summary>
        PromptCacheHitRate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PromptCacheHitRateConditionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptCacheHitRateConditionType value)
        {
            return value switch
            {
                PromptCacheHitRateConditionType.PromptCacheHitRate => "prompt_cache_hit_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptCacheHitRateConditionType? ToEnum(string value)
        {
            return value switch
            {
                "prompt_cache_hit_rate" => PromptCacheHitRateConditionType.PromptCacheHitRate,
                _ => null,
            };
        }
    }
}