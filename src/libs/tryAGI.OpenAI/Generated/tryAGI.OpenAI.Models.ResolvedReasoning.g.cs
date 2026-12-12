
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The reasoning settings used for this response.
    /// </summary>
    public sealed partial class ResolvedReasoning
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ReasoningModeEnumJsonConverter))]
        public global::tryAGI.OpenAI.ReasoningModeEnum? Mode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effort")]
        public global::tryAGI.OpenAI.ReasoningEffortEnum? Effort { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public global::tryAGI.OpenAI.ReasoningSummaryEnum? Summary { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context")]
        public global::tryAGI.OpenAI.ReasoningContextEffectiveEnum? Context { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generate_summary")]
        public global::tryAGI.OpenAI.ReasoningSummaryEnum? GenerateSummary { get; set; }

        /// <summary>
        /// Experimental reasoning capabilities used for this response.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("experimental")]
        public global::tryAGI.OpenAI.ExperimentalReasoning? Experimental { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResolvedReasoning" /> class.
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
        public ResolvedReasoning(
            global::tryAGI.OpenAI.ReasoningModeEnum? mode,
            global::tryAGI.OpenAI.ReasoningEffortEnum? effort,
            global::tryAGI.OpenAI.ReasoningSummaryEnum? summary,
            global::tryAGI.OpenAI.ReasoningContextEffectiveEnum? context,
            global::tryAGI.OpenAI.ExperimentalReasoning? experimental)
        {
            this.Mode = mode;
            this.Effort = effort;
            this.Summary = summary;
            this.Context = context;
            this.Experimental = experimental;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResolvedReasoning" /> class.
        /// </summary>
        public ResolvedReasoning()
        {
        }

    }
}