
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: prompt_cache_hit_rate
    /// </summary>
    public enum PromptCacheHitRateConditionParamsType
    {
        /// <summary>
        ///
        /// </summary>
        PromptCacheHitRate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PromptCacheHitRateConditionParamsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptCacheHitRateConditionParamsType value)
        {
            return value switch
            {
                PromptCacheHitRateConditionParamsType.PromptCacheHitRate => "prompt_cache_hit_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptCacheHitRateConditionParamsType? ToEnum(string value)
        {
            return value switch
            {
                "prompt_cache_hit_rate" => PromptCacheHitRateConditionParamsType.PromptCacheHitRate,
                _ => null,
            };
        }
    }
}