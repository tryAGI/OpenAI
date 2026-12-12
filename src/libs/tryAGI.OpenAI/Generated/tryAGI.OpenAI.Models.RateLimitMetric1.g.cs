
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum RateLimitMetric1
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
    public static class RateLimitMetric1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RateLimitMetric1 value)
        {
            return value switch
            {
                RateLimitMetric1.Rpm => "rpm",
                RateLimitMetric1.Tpm => "tpm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RateLimitMetric1? ToEnum(string value)
        {
            return value switch
            {
                "rpm" => RateLimitMetric1.Rpm,
                "tpm" => RateLimitMetric1.Tpm,
                _ => null,
            };
        }
    }
}