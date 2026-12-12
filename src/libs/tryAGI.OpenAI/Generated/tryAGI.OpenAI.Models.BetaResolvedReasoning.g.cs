
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The reasoning settings used for this response.
    /// </summary>
    public sealed partial class BetaResolvedReasoning
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaReasoningModeEnumJsonConverter))]
        public global::tryAGI.OpenAI.BetaReasoningModeEnum? Mode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effort")]
        public global::tryAGI.OpenAI.BetaReasoningEffortEnum? Effort { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public global::tryAGI.OpenAI.BetaReasoningSummaryEnum? Summary { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context")]
        public global::tryAGI.OpenAI.BetaReasoningContextEffectiveEnum? Context { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generate_summary")]
        public global::tryAGI.OpenAI.BetaReasoningSummaryEnum? GenerateSummary { get; set; }

        /// <summary>
        /// Experimental reasoning capabilities used for this response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("experimental")]
        public global::tryAGI.OpenAI.BetaExperimentalReasoning? Experimental { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResolvedReasoning" /> class.
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="effort"></param>
        /// <param name="summary"></param>
        /// <param name="context"></param>
        /// <param name="experimental">
        /// Experimental reasoning capabilities used for this response.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResolvedReasoning(
            global::tryAGI.OpenAI.BetaReasoningModeEnum? mode,
            global::tryAGI.OpenAI.BetaReasoningEffortEnum? effort,
            global::tryAGI.OpenAI.BetaReasoningSummaryEnum? summary,
            global::tryAGI.OpenAI.BetaReasoningContextEffectiveEnum? context,
            global::tryAGI.OpenAI.BetaExperimentalReasoning? experimental)
        {
            this.Mode = mode;
            this.Effort = effort;
            this.Summary = summary;
            this.Context = context;
            this.Experimental = experimental;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResolvedReasoning" /> class.
        /// </summary>
        public BetaResolvedReasoning()
        {
        }

    }
}