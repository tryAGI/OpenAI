
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Enables notes in a project-owned memory store.
    /// </summary>
    public sealed partial class PersistedAgentToolConfigParamMemory
    {
        /// <summary>
        /// The type of the object. Always `memory`.<br/>
        /// Default Value: memory
        /// </summary>
        /// <default>global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemoryType.Memory</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.PersistedAgentToolConfigParamMemoryTypeJsonConverter))]
        public global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemoryType Type { get; set; } = global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemoryType.Memory;

        /// <summary>
        /// Share an existing store in this project, or omit to create a store for the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("store_id")]
        public string? StoreId { get; set; }

        /// <summary>
        /// Additional instructions for this memory store.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistedAgentToolConfigParamMemory" /> class.
        /// </summary>
        /// <param name="storeId">
        /// Share an existing store in this project, or omit to create a store for the session.
        /// </param>
        /// <param name="instructions">
        /// Additional instructions for this memory store.
        /// </param>
        /// <param name="type">
        /// The type of the object. Always `memory`.<br/>
        /// Default Value: memory
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PersistedAgentToolConfigParamMemory(
            string? storeId,
            string? instructions,
            global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemoryType type = global::tryAGI.OpenAI.PersistedAgentToolConfigParamMemoryType.Memory)
        {
            this.Type = type;
            this.StoreId = storeId;
            this.Instructions = instructions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PersistedAgentToolConfigParamMemory" /> class.
        /// </summary>
        public PersistedAgentToolConfigParamMemory()
        {
        }

    }
}