
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum PersistentReasoningDeadline
    {
        /// <summary>
        ///
        /// </summary>
        x24h,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PersistentReasoningDeadlineExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PersistentReasoningDeadline value)
        {
            return value switch
            {
                PersistentReasoningDeadline.x24h => "24h",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PersistentReasoningDeadline? ToEnum(string value)
        {
            return value switch
            {
                "24h" => PersistentReasoningDeadline.x24h,
                _ => null,
            };
        }
    }
}