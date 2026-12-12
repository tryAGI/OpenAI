
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentToolResourceDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Automations,
        /// <summary>
        ///
        /// </summary>
        ComputerUse,
        /// <summary>
        ///
        /// </summary>
        Function,
        /// <summary>
        ///
        /// </summary>
        History,
        /// <summary>
        ///
        /// </summary>
        Mcp,
        /// <summary>
        ///
        /// </summary>
        Memory,
        /// <summary>
        ///
        /// </summary>
        ProgrammaticToolCalling,
        /// <summary>
        ///
        /// </summary>
        WebSearch,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentToolResourceDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentToolResourceDiscriminatorType value)
        {
            return value switch
            {
                AgentToolResourceDiscriminatorType.Automations => "automations",
                AgentToolResourceDiscriminatorType.ComputerUse => "computer_use",
                AgentToolResourceDiscriminatorType.Function => "function",
                AgentToolResourceDiscriminatorType.History => "history",
                AgentToolResourceDiscriminatorType.Mcp => "mcp",
                AgentToolResourceDiscriminatorType.Memory => "memory",
                AgentToolResourceDiscriminatorType.ProgrammaticToolCalling => "programmatic_tool_calling",
                AgentToolResourceDiscriminatorType.WebSearch => "web_search",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentToolResourceDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "automations" => AgentToolResourceDiscriminatorType.Automations,
                "computer_use" => AgentToolResourceDiscriminatorType.ComputerUse,
                "function" => AgentToolResourceDiscriminatorType.Function,
                "history" => AgentToolResourceDiscriminatorType.History,
                "mcp" => AgentToolResourceDiscriminatorType.Mcp,
                "memory" => AgentToolResourceDiscriminatorType.Memory,
                "programmatic_tool_calling" => AgentToolResourceDiscriminatorType.ProgrammaticToolCalling,
                "web_search" => AgentToolResourceDiscriminatorType.WebSearch,
                _ => null,
            };
        }
    }
}