
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Search, list, and read indexed session history.
    /// </summary>
    public sealed partial class PersistedAgentToolConfigParamHistory
    {
        /// <summary>
        /// The type of the object. Always `history`.<br/>
        /// Default Value: history
        /// </summary>
        /// <default>global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistoryType.History</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.PersistedAgentToolConfigParamHistoryTypeJsonConverter))]
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistoryType Type { get; set; } = global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistoryType.History;

        /// <summary>
        /// Reuse a project-owned history store, or omit to create one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("store_id")]
        public string? StoreId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistedAgentToolConfigParamHistory" /> class.
        /// </summary>
        /// <param name="storeId">
        /// Reuse a project-owned history store, or omit to create one.
        /// </param>
        /// <param name="type">
        /// The type of the object. Always `history`.<br/>
        /// Default Value: history
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PersistedAgentToolConfigParamHistory(
            string? storeId,
            global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistoryType type = global::tryAGI.OpenAI.PersistedAgentToolConfigParamHistoryType.History)
        {
            this.Type = type;
            this.StoreId = storeId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistedAgentToolConfigParamHistory" /> class.
        /// </summary>
        public PersistedAgentToolConfigParamHistory()
        {
        }

    }
}