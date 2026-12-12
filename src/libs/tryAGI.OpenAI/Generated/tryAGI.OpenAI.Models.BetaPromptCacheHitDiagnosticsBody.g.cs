
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaPromptCacheHitDiagnosticsBody
    {
        /// <summary>
        /// Default Value: cache_hit
        /// </summary>
        /// <default>"cache_hit"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "cache_hit";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPromptCacheHitDiagnosticsBody" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: cache_hit
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaPromptCacheHitDiagnosticsBody(
            string type = "cache_hit")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPromptCacheHitDiagnosticsBody" /> class.
        /// </summary>
        public BetaPromptCacheHitDiagnosticsBody()
        {
        }

    }
}