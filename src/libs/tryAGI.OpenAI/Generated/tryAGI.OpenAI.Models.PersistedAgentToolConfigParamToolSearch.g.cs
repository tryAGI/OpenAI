
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Discovers deferred function tools and loads them into the model context.
    /// </summary>
    public sealed partial class PersistedAgentToolConfigParamToolSearch
    {
        /// <summary>
        /// The type of the object. Always `tool_search`.<br/>
        /// Default Value: tool_search
        /// </summary>
        /// <default>"tool_search"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "tool_search";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistedAgentToolConfigParamToolSearch" /> class.
        /// </summary>
        /// <param name="type">
        /// The type of the object. Always `tool_search`.<br/>
        /// Default Value: tool_search
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PersistedAgentToolConfigParamToolSearch(
            string type = "tool_search")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistedAgentToolConfigParamToolSearch" /> class.
        /// </summary>
        public PersistedAgentToolConfigParamToolSearch()
        {
        }

    }
}