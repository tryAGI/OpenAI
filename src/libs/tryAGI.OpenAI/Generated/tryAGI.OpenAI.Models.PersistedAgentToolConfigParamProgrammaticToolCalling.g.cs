
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Enables calling tools from model-generated code.
    /// </summary>
    public sealed partial class PersistedAgentToolConfigParamProgrammaticToolCalling
    {
        /// <summary>
        /// The type of the object. Always `programmatic_tool_calling`.<br/>
        /// Default Value: programmatic_tool_calling
        /// </summary>
        /// <default>"programmatic_tool_calling"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "programmatic_tool_calling";

        /// <summary>
        /// Whether tools can be called from model-generated code. Defaults to `true`.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistedAgentToolConfigParamProgrammaticToolCalling" /> class.
        /// </summary>
        /// <param name="enabled">
        /// Whether tools can be called from model-generated code. Defaults to `true`.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="type">
        /// The type of the object. Always `programmatic_tool_calling`.<br/>
        /// Default Value: programmatic_tool_calling
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PersistedAgentToolConfigParamProgrammaticToolCalling(
            bool? enabled,
            string type = "programmatic_tool_calling")
        {
            this.Type = type;
            this.Enabled = enabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistedAgentToolConfigParamProgrammaticToolCalling" /> class.
        /// </summary>
        public PersistedAgentToolConfigParamProgrammaticToolCalling()
        {
        }

    }
}