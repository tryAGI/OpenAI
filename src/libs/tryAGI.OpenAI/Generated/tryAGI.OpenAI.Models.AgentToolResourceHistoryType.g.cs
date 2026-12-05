
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The type of the object. Always `history`.<br/>
    /// Default Value: history
    /// </summary>
    public enum AgentToolResourceHistoryType
    {
        /// <summary>
        ///
        /// </summary>
        History,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentToolResourceHistoryTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentToolResourceHistoryType value)
        {
            return value switch
            {
                AgentToolResourceHistoryType.History => "history",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentToolResourceHistoryType? ToEnum(string value)
        {
            return value switch
            {
                "history" => AgentToolResourceHistoryType.History,
                _ => null,
            };
        }
    }
}