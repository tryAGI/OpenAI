
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The status of the item, populated when items are returned via API.
    /// </summary>
    public enum BetaResponsesWebSocketUserMessageStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        Incomplete,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaResponsesWebSocketUserMessageStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaResponsesWebSocketUserMessageStatus value)
        {
            return value switch
            {
                BetaResponsesWebSocketUserMessageStatus.Completed => "completed",
                BetaResponsesWebSocketUserMessageStatus.InProgress => "in_progress",
                BetaResponsesWebSocketUserMessageStatus.Incomplete => "incomplete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaResponsesWebSocketUserMessageStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => BetaResponsesWebSocketUserMessageStatus.Completed,
                "in_progress" => BetaResponsesWebSocketUserMessageStatus.InProgress,
                "incomplete" => BetaResponsesWebSocketUserMessageStatus.Incomplete,
                _ => null,
            };
        }
    }
}