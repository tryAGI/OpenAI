
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaResponsesWebSocketUserMessageType
    {
        /// <summary>
        ///
        /// </summary>
        Message,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaResponsesWebSocketUserMessageTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaResponsesWebSocketUserMessageType value)
        {
            return value switch
            {
                BetaResponsesWebSocketUserMessageType.Message => "message",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaResponsesWebSocketUserMessageType? ToEnum(string value)
        {
            return value switch
            {
                "message" => BetaResponsesWebSocketUserMessageType.Message,
                _ => null,
            };
        }
    }
}