
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ReasoningContextEffectiveEnum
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
    public static class ReasoningContextEffectiveEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReasoningContextEffectiveEnum value)
        {
            return value switch
            {
                ReasoningContextEffectiveEnum.AllTurns => "all_turns",
                ReasoningContextEffectiveEnum.CurrentTurn => "current_turn",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReasoningContextEffectiveEnum? ToEnum(string value)
        {
            return value switch
            {
                "all_turns" => ReasoningContextEffectiveEnum.AllTurns,
                "current_turn" => ReasoningContextEffectiveEnum.CurrentTurn,
                _ => null,
            };
        }
    }
}