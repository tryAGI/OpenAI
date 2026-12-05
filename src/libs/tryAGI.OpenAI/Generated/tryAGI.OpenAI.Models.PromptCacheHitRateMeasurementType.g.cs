
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: prompt_cache_hit_rate
    /// </summary>
    public enum PromptCacheHitRateMeasurementType
    {
        /// <summary>
        ///
        /// </summary>
        PromptCacheHitRate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PromptCacheHitRateMeasurementTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptCacheHitRateMeasurementType value)
        {
            return value switch
            {
                PromptCacheHitRateMeasurementType.PromptCacheHitRate => "prompt_cache_hit_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptCacheHitRateMeasurementType? ToEnum(string value)
        {
            return value switch
            {
                "prompt_cache_hit_rate" => PromptCacheHitRateMeasurementType.PromptCacheHitRate,
                _ => null,
            };
        }
    }
}