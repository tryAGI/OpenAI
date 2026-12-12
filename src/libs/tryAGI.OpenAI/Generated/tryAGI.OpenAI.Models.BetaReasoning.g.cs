
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Configuration options for<br/>
    /// [reasoning models](https://developers.openai.com/api/docs/guides/reasoning).
    /// </summary>
    public sealed partial class BetaReasoning
    {
        /// <summary>
        /// Controls the reasoning execution mode for the request.<br/>
        /// When returned on a response, this is the effective execution mode.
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
        /// Experimental reasoning capabilities.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("experimental")]
        public global::tryAGI.OpenAI.BetaExperimentalReasoningParam? Experimental { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public global::tryAGI.OpenAI.BetaReasoningSummary? Summary { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context")]
        public global::tryAGI.OpenAI.BetaReasoningContext? Context { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generate_summary")]
        public global::tryAGI.OpenAI.BetaReasoningGenerateSummary? GenerateSummary { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReasoning" /> class.
        /// </summary>
        /// <param name="mode">
        /// Controls the reasoning execution mode for the request.<br/>
        /// When returned on a response, this is the effective execution mode.
        /// </param>
        /// <param name="effort"></param>
        /// <param name="experimental">
        /// Experimental reasoning capabilities.
        /// </param>
        /// <param name="summary"></param>
        /// <param name="context"></param>
        /// <param name="generateSummary"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaReasoning(
            global::tryAGI.OpenAI.BetaReasoningModeEnum? mode,
            global::tryAGI.OpenAI.BetaReasoningEffortEnum? effort,
            global::tryAGI.OpenAI.BetaExperimentalReasoningParam? experimental,
            global::tryAGI.OpenAI.BetaReasoningSummary? summary,
            global::tryAGI.OpenAI.BetaReasoningContext? context,
            global::tryAGI.OpenAI.BetaReasoningGenerateSummary? generateSummary)
        {
            this.Mode = mode;
            this.Effort = effort;
            this.Experimental = experimental;
            this.Summary = summary;
            this.Context = context;
            this.GenerateSummary = generateSummary;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReasoning" /> class.
        /// </summary>
        public BetaReasoning()
        {
        }

    }
}