
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SessionMessageParamDeveloper
    {
        /// <summary>
        /// The type of the object. Always `developer`.<br/>
        /// Default Value: developer
        /// </summary>
        /// <default>"developer"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public string Role { get; set; } = "developer";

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.SessionTextParamJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.SessionTextParam Content { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionMessageParamDeveloper" /> class.
        /// </summary>
        /// <param name="content"></param>
        /// <param name="type">
        /// The type of a message item.<br/>
        /// Default Value: message
        /// </param>
        /// <param name="role">
        /// The type of the object. Always `developer`.<br/>
        /// Default Value: developer
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SessionMessageParamDeveloper(
            global::tryAGI.OpenAI.SessionTextParam content,
            string? type,
            string role = "developer")
        {
            this.Role = role;
            this.Type = type;
            this.Content = content;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionMessageParamDeveloper" /> class.
        /// </summary>
        public SessionMessageParamDeveloper()
        {
        }

    }
}