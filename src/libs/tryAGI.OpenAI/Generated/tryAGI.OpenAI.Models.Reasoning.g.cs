
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Configuration options for<br/>
    /// [reasoning models](https://developers.openai.com/api/docs/guides/reasoning).
    /// </summary>
    public sealed partial class Reasoning
    {
        /// <summary>
        /// Controls the reasoning execution mode for the request.<br/>
        /// When returned on a response, this is the effective execution mode.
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
        /// Experimental reasoning capabilities.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("experimental")]
        public global::tryAGI.OpenAI.ExperimentalReasoningParam? Experimental { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public global::tryAGI.OpenAI.ReasoningSummary? Summary { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context")]
        public global::tryAGI.OpenAI.ReasoningContext? Context { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generate_summary")]
        public global::tryAGI.OpenAI.ReasoningGenerateSummary? GenerateSummary { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Reasoning" /> class.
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
        public Reasoning(
            global::tryAGI.OpenAI.ReasoningModeEnum? mode,
            global::tryAGI.OpenAI.ReasoningEffortEnum? effort,
            global::tryAGI.OpenAI.ExperimentalReasoningParam? experimental,
            global::tryAGI.OpenAI.ReasoningSummary? summary,
            global::tryAGI.OpenAI.ReasoningContext? context,
            global::tryAGI.OpenAI.ReasoningGenerateSummary? generateSummary)
        {
            this.Mode = mode;
            this.Effort = effort;
            this.Experimental = experimental;
            this.Summary = summary;
            this.Context = context;
            this.GenerateSummary = generateSummary;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Reasoning" /> class.
        /// </summary>
        public Reasoning()
        {
        }

    }
}