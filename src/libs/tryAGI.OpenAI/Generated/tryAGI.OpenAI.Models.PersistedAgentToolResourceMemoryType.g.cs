
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The type of the object. Always `memory`.<br/>
    /// Default Value: memory
    /// </summary>
    public enum PersistedAgentToolResourceMemoryType
    {
        /// <summary>
        ///
        /// </summary>
        Memory,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PersistedAgentToolResourceMemoryTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PersistedAgentToolResourceMemoryType value)
        {
            return value switch
            {
                PersistedAgentToolResourceMemoryType.Memory => "memory",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PersistedAgentToolResourceMemoryType? ToEnum(string value)
        {
            return value switch
            {
                "memory" => PersistedAgentToolResourceMemoryType.Memory,
                _ => null,
            };
        }
    }
}