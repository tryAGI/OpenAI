
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The type of the object. Always `history`.<br/>
    /// Default Value: history
    /// </summary>
    public enum PersistedAgentToolResourceHistoryType
    {
        /// <summary>
        ///
        /// </summary>
        History,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PersistedAgentToolResourceHistoryTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PersistedAgentToolResourceHistoryType value)
        {
            return value switch
            {
                PersistedAgentToolResourceHistoryType.History => "history",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PersistedAgentToolResourceHistoryType? ToEnum(string value)
        {
            return value switch
            {
                "history" => PersistedAgentToolResourceHistoryType.History,
                _ => null,
            };
        }
    }
}