
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Allow up to 24 hours for the turn, including time spent waiting for tools. The `reasoning_deadline` item records the exact UTC cutoff.
    /// </summary>
    public enum PersistentReasoningParamDeadline
    {
        /// <summary>
        ///
        /// </summary>
        x24h,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PersistentReasoningParamDeadlineExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PersistentReasoningParamDeadline value)
        {
            return value switch
            {
                PersistentReasoningParamDeadline.x24h => "24h",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PersistentReasoningParamDeadline? ToEnum(string value)
        {
            return value switch
            {
                "24h" => PersistentReasoningParamDeadline.x24h,
                _ => null,
            };
        }
    }
}