
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaReasoningContextEffectiveEnum
    {
        /// <summary>
        ///
        /// </summary>
        AllTurns,
        /// <summary>
        ///
        /// </summary>
        CurrentTurn,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaReasoningContextEffectiveEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaReasoningContextEffectiveEnum value)
        {
            return value switch
            {
                BetaReasoningContextEffectiveEnum.AllTurns => "all_turns",
                BetaReasoningContextEffectiveEnum.CurrentTurn => "current_turn",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaReasoningContextEffectiveEnum? ToEnum(string value)
        {
            return value switch
            {
                "all_turns" => BetaReasoningContextEffectiveEnum.AllTurns,
                "current_turn" => BetaReasoningContextEffectiveEnum.CurrentTurn,
                _ => null,
            };
        }
    }
}