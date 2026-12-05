
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum RateLimitMetric
    {
        /// <summary>
        ///
        /// </summary>
        Rpm,
        /// <summary>
        ///
        /// </summary>
        Tpm,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RateLimitMetricExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RateLimitMetric value)
        {
            return value switch
            {
                RateLimitMetric.Rpm => "rpm",
                RateLimitMetric.Tpm => "tpm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RateLimitMetric? ToEnum(string value)
        {
            return value switch
            {
                "rpm" => RateLimitMetric.Rpm,
                "tpm" => RateLimitMetric.Tpm,
                _ => null,
            };
        }
    }
}