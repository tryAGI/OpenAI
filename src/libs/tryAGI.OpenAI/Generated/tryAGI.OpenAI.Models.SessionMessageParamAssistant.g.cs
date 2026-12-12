
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SessionMessageParamAssistant
    {
        /// <summary>
        /// The type of the object. Always `assistant`.<br/>
        /// Default Value: assistant
        /// </summary>
        /// <default>"assistant"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public string Role { get; set; } = "assistant";

        /// <summary>
        /// The type of a message item.<br/>
        /// Default Value: message
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.AssistantTextParamJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.AssistantTextParam Content { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phase")]
        public global::tryAGI.OpenAI.MessagePhaseParam2? Phase { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionMessageParamAssistant" /> class.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="type">
        /// The type of a message item.<br/>
        /// Default Value: message
        /// </param>
        /// <param name="phase"></param>
        /// <param name="role">
        /// The type of the object. Always `assistant`.<br/>
        /// Default Value: assistant
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SessionMessageParamAssistant(
            global::tryAGI.OpenAI.AssistantTextParam content,
            string? type,
            global::tryAGI.OpenAI.MessagePhaseParam2? phase,
            string role = "assistant")
        {
            this.Role = role;
            this.Type = type;
            this.Content = content;
            this.Phase = phase;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionMessageParamAssistant" /> class.
        /// </summary>
        public SessionMessageParamAssistant()
        {
        }

    }
}