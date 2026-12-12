
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A user message containing text, images, files, audio, or video references.<br/>
    /// Each `input_audio` part requires exactly one source, either a base64 data<br/>
    /// URL in `audio_url` or an uploaded file ID in `file_id`.
    /// </summary>
    public sealed partial class ResponsesAudioUserMessage
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponsesAudioUserMessageTypeJsonConverter))]
        public global::tryAGI.OpenAI.ResponsesAudioUserMessageType? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponsesAudioUserMessageRoleJsonConverter))]
        public global::tryAGI.OpenAI.ResponsesAudioUserMessageRole Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesUserInputContent> Content { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesAudioUserMessage" /> class.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="type"></param>
        /// <param name="role"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponsesAudioUserMessage(
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponsesUserInputContent> content,
            global::tryAGI.OpenAI.ResponsesAudioUserMessageType? type,
            global::tryAGI.OpenAI.ResponsesAudioUserMessageRole role)
        {
            this.Type = type;
            this.Role = role;
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponsesAudioUserMessage" /> class.
        /// </summary>
        public ResponsesAudioUserMessage()
        {
        }

    }
}