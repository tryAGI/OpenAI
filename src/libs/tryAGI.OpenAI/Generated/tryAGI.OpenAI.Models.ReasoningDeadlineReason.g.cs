
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ReasoningDeadlineReason
    {
        /// <summary>
        ///
        /// </summary>
        Activated,
        /// <summary>
        ///
        /// </summary>
        TurnStart,
        /// <summary>
        ///
        /// </summary>
        Updated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReasoningDeadlineReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReasoningDeadlineReason value)
        {
            return value switch
            {
                ReasoningDeadlineReason.Activated => "activated",
                ReasoningDeadlineReason.TurnStart => "turn_start",
                ReasoningDeadlineReason.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReasoningDeadlineReason? ToEnum(string value)
        {
            return value switch
            {
                "activated" => ReasoningDeadlineReason.Activated,
                "turn_start" => ReasoningDeadlineReason.TurnStart,
                "updated" => ReasoningDeadlineReason.Updated,
                _ => null,
            };
        }
    }
}