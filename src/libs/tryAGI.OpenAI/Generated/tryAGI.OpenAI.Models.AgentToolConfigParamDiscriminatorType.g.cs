
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentToolConfigParamDiscriminatorType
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
        ToolSearch,
        /// <summary>
        ///
        /// </summary>
        WebSearch,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentToolConfigParamDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentToolConfigParamDiscriminatorType value)
        {
            return value switch
            {
                AgentToolConfigParamDiscriminatorType.Automations => "automations",
                AgentToolConfigParamDiscriminatorType.ComputerUse => "computer_use",
                AgentToolConfigParamDiscriminatorType.Function => "function",
                AgentToolConfigParamDiscriminatorType.History => "history",
                AgentToolConfigParamDiscriminatorType.Mcp => "mcp",
                AgentToolConfigParamDiscriminatorType.Memory => "memory",
                AgentToolConfigParamDiscriminatorType.ProgrammaticToolCalling => "programmatic_tool_calling",
                AgentToolConfigParamDiscriminatorType.ToolSearch => "tool_search",
                AgentToolConfigParamDiscriminatorType.WebSearch => "web_search",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentToolConfigParamDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "automations" => AgentToolConfigParamDiscriminatorType.Automations,
                "computer_use" => AgentToolConfigParamDiscriminatorType.ComputerUse,
                "function" => AgentToolConfigParamDiscriminatorType.Function,
                "history" => AgentToolConfigParamDiscriminatorType.History,
                "mcp" => AgentToolConfigParamDiscriminatorType.Mcp,
                "memory" => AgentToolConfigParamDiscriminatorType.Memory,
                "programmatic_tool_calling" => AgentToolConfigParamDiscriminatorType.ProgrammaticToolCalling,
                "tool_search" => AgentToolConfigParamDiscriminatorType.ToolSearch,
                "web_search" => AgentToolConfigParamDiscriminatorType.WebSearch,
                _ => null,
            };
        }
    }
}