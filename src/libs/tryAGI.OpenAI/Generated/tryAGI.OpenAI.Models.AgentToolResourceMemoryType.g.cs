
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The type of the object. Always `memory`.<br/>
    /// Default Value: memory
    /// </summary>
    public enum AgentToolResourceMemoryType
    {
        /// <summary>
        ///
        /// </summary>
        Memory,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentToolResourceMemoryTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentToolResourceMemoryType value)
        {
            return value switch
            {
                AgentToolResourceMemoryType.Memory => "memory",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentToolResourceMemoryType? ToEnum(string value)
        {
            return value switch
            {
                "memory" => AgentToolResourceMemoryType.Memory,
                _ => null,
            };
        }
    }
}