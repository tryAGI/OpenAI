
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaPromptCacheComparisonResponseNotFoundDiagnosticsBody
    {
        /// <summary>
        /// Default Value: comparison_response_not_found
        /// </summary>
        /// <default>"comparison_response_not_found"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "comparison_response_not_found";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPromptCacheComparisonResponseNotFoundDiagnosticsBody" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: comparison_response_not_found
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaPromptCacheComparisonResponseNotFoundDiagnosticsBody(
            string type = "comparison_response_not_found")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPromptCacheComparisonResponseNotFoundDiagnosticsBody" /> class.
        /// </summary>
        public BetaPromptCacheComparisonResponseNotFoundDiagnosticsBody()
        {
        }

    }
}