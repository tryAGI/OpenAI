
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Represents the use of a local environment to perform shell actions.
    /// </summary>
    public sealed partial class BetaLocalEnvironmentResource
    {
        /// <summary>
        /// The environment type. Always `local`.<br/>
        /// Default Value: local
        /// </summary>
        /// <default>"local"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "local";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaLocalEnvironmentResource" /> class.
        /// </summary>
        /// <param name="type">
        /// The environment type. Always `local`.<br/>
        /// Default Value: local
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaLocalEnvironmentResource(
            string type = "local")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaLocalEnvironmentResource" /> class.
        /// </summary>
        public BetaLocalEnvironmentResource()
        {
        }

    }
}