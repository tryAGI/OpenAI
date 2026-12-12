
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Sends the client ID without a client secret.
    /// </summary>
    public sealed partial class CreateMcpOauthTokenEndpointAuthParamNone
    {
        /// <summary>
        /// The type of the object. Always `none`.<br/>
        /// Default Value: none
        /// </summary>
        /// <default>"none"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "none";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateMcpOauthTokenEndpointAuthParamNone" /> class.
        /// </summary>
        /// <param name="type">
        /// The type of the object. Always `none`.<br/>
        /// Default Value: none
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateMcpOauthTokenEndpointAuthParamNone(
            string type = "none")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateMcpOauthTokenEndpointAuthParamNone" /> class.
        /// </summary>
        public CreateMcpOauthTokenEndpointAuthParamNone()
        {
        }

    }
}