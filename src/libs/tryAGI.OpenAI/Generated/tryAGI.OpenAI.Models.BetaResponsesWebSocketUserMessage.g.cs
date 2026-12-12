
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A user message with text, images, files, audio, video references, or temporary content buffers. Buffer references<br/>
    /// are only accepted over WebSocket, in the content of a user message.
    /// </summary>
    public sealed partial class BetaResponsesWebSocketUserMessage
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaResponsesWebSocketUserMessageTypeJsonConverter))]
        public global::tryAGI.OpenAI.BetaResponsesWebSocketUserMessageType? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaResponsesWebSocketUserMessageRoleJsonConverter))]
        public global::tryAGI.OpenAI.BetaResponsesWebSocketUserMessageRole Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<global::tryAGI.OpenAI.AnyOf<global::tryAGI.OpenAI.BetaResponsesUserInputContent?, global::tryAGI.OpenAI.BetaContentPartBufferReference>>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.AnyOf<string, global::System.Collections.Generic.IList<global::tryAGI.OpenAI.AnyOf<global::tryAGI.OpenAI.BetaResponsesUserInputContent?, global::tryAGI.OpenAI.BetaContentPartBufferReference>>> Content { get; set; }

        /// <summary>
        /// The agent that produced this item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::tryAGI.OpenAI.BetaAgentTag? Agent { get; set; }

        /// <summary>
        /// The status of the item, populated when items are returned via API.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaResponsesWebSocketUserMessageStatusJsonConverter))]
        public global::tryAGI.OpenAI.BetaResponsesWebSocketUserMessageStatus? Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponsesWebSocketUserMessage" /> class.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="type"></param>
        /// <param name="role"></param>
        /// <param name="agent">
        /// The agent that produced this item.
        /// </param>
        /// <param name="status">
        /// The status of the item, populated when items are returned via API.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResponsesWebSocketUserMessage(
            global::tryAGI.OpenAI.AnyOf<string, global::System.Collections.Generic.IList<global::tryAGI.OpenAI.AnyOf<global::tryAGI.OpenAI.BetaResponsesUserInputContent?, global::tryAGI.OpenAI.BetaContentPartBufferReference>>> content,
            global::tryAGI.OpenAI.BetaResponsesWebSocketUserMessageType? type,
            global::tryAGI.OpenAI.BetaResponsesWebSocketUserMessageRole role,
            global::tryAGI.OpenAI.BetaAgentTag? agent,
            global::tryAGI.OpenAI.BetaResponsesWebSocketUserMessageStatus? status)
        {
            this.Type = type;
            this.Role = role;
            this.Content = content;
            this.Agent = agent;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponsesWebSocketUserMessage" /> class.
        /// </summary>
        public BetaResponsesWebSocketUserMessage()
        {
        }

    }
}