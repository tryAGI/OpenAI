
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The status of the item, populated when items are returned via API.
    /// </summary>
    public enum ResponsesWebSocketUserMessageStatus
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
    public static class ResponsesWebSocketUserMessageStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesWebSocketUserMessageStatus value)
        {
            return value switch
            {
                ResponsesWebSocketUserMessageStatus.Completed => "completed",
                ResponsesWebSocketUserMessageStatus.InProgress => "in_progress",
                ResponsesWebSocketUserMessageStatus.Incomplete => "incomplete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesWebSocketUserMessageStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => ResponsesWebSocketUserMessageStatus.Completed,
                "in_progress" => ResponsesWebSocketUserMessageStatus.InProgress,
                "incomplete" => ResponsesWebSocketUserMessageStatus.Incomplete,
                _ => null,
            };
        }
    }
}