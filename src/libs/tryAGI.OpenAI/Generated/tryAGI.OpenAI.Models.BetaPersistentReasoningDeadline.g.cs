
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaPersistentReasoningDeadline
    {
        /// <summary>
        ///
        /// </summary>
        x24h,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaPersistentReasoningDeadlineExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaPersistentReasoningDeadline value)
        {
            return value switch
            {
                BetaPersistentReasoningDeadline.x24h => "24h",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaPersistentReasoningDeadline? ToEnum(string value)
        {
            return value switch
            {
                "24h" => BetaPersistentReasoningDeadline.x24h,
                _ => null,
            };
        }
    }
}