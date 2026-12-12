
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The phase of an assistant message.
    /// </summary>
    public enum MessagePhaseParam2
    {
        /// <summary>
        ///
        /// </summary>
        Commentary,
        /// <summary>
        ///
        /// </summary>
        FinalAnswer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MessagePhaseParam2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MessagePhaseParam2 value)
        {
            return value switch
            {
                MessagePhaseParam2.Commentary => "commentary",
                MessagePhaseParam2.FinalAnswer => "final_answer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MessagePhaseParam2? ToEnum(string value)
        {
            return value switch
            {
                "commentary" => MessagePhaseParam2.Commentary,
                "final_answer" => MessagePhaseParam2.FinalAnswer,
                _ => null,
            };
        }
    }
}