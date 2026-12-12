
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaReasoningDeadlineReason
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
    public static class BetaReasoningDeadlineReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaReasoningDeadlineReason value)
        {
            return value switch
            {
                BetaReasoningDeadlineReason.Activated => "activated",
                BetaReasoningDeadlineReason.TurnStart => "turn_start",
                BetaReasoningDeadlineReason.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaReasoningDeadlineReason? ToEnum(string value)
        {
            return value switch
            {
                "activated" => BetaReasoningDeadlineReason.Activated,
                "turn_start" => BetaReasoningDeadlineReason.TurnStart,
                "updated" => BetaReasoningDeadlineReason.Updated,
                _ => null,
            };
        }
    }
}