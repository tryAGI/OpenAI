
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A user message with text, images, files, audio, video references, or temporary content buffers. Buffer references<br/>
    /// are only accepted over WebSocket, in the content of a user message.
    /// </summary>
    public sealed partial class ResponsesWebSocketUserMessage
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponsesWebSocketUserMessageTypeJsonConverter))]
        public global::tryAGI.OpenAI.ResponsesWebSocketUserMessageType? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponsesWebSocketUserMessageRoleJsonConverter))]
        public global::tryAGI.OpenAI.ResponsesWebSocketUserMessageRole Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<global::tryAGI.OpenAI.AnyOf<global::tryAGI.OpenAI.ResponsesUserInputContent?, global::tryAGI.OpenAI.ContentPartBufferReference>>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.AnyOf<string, global::System.Collections.Generic.IList<global::tryAGI.OpenAI.AnyOf<global::tryAGI.OpenAI.ResponsesUserInputContent?, global::tryAGI.OpenAI.ContentPartBufferReference>>> Content { get; set; }

        /// <summary>
        /// The status of the item, populated when items are returned via API.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponsesWebSocketUserMessageStatusJsonConverter))]
        public global::tryAGI.OpenAI.ResponsesWebSocketUserMessageStatus? Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesWebSocketUserMessage" /> class.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="type"></param>
        /// <param name="role"></param>
        /// <param name="status">
        /// The status of the item, populated when items are returned via API.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesWebSocketUserMessage(
            global::tryAGI.OpenAI.AnyOf<string, global::System.Collections.Generic.IList<global::tryAGI.OpenAI.AnyOf<global::tryAGI.OpenAI.ResponsesUserInputContent?, global::tryAGI.OpenAI.ContentPartBufferReference>>> content,
            global::tryAGI.OpenAI.ResponsesWebSocketUserMessageType? type,
            global::tryAGI.OpenAI.ResponsesWebSocketUserMessageRole role,
            global::tryAGI.OpenAI.ResponsesWebSocketUserMessageStatus? status)
        {
            this.Type = type;
            this.Role = role;
            this.Content = content;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesWebSocketUserMessage" /> class.
        /// </summary>
        public ResponsesWebSocketUserMessage()
        {
        }

    }
}