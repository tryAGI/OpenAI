
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateProjectTextWatermarkingBody
    {
        /// <summary>
        /// Replace the selected model IDs. An empty list disables watermarking. Accepts at most 100 distinct model IDs; duplicates are ignored.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled_model_ids")]
        public global::System.Collections.Generic.IList<string>? EnabledModelIds { get; set; }

        /// <summary>
        /// Use organization_default to restore inheritance without enabled_model_ids. Use project_override with enabled_model_ids to create an override. A model list without source also creates an override.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ProjectTextWatermarkingSourceJsonConverter))]
        public global::tryAGI.OpenAI.ProjectTextWatermarkingSource? Source { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectTextWatermarkingBody" /> class.
        /// </summary>
        /// <param name="enabledModelIds">
        /// Replace the selected model IDs. An empty list disables watermarking. Accepts at most 100 distinct model IDs; duplicates are ignored.
        /// </param>
        /// <param name="source">
        /// Use organization_default to restore inheritance without enabled_model_ids. Use project_override with enabled_model_ids to create an override. A model list without source also creates an override.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateProjectTextWatermarkingBody(
            global::System.Collections.Generic.IList<string>? enabledModelIds,
            global::tryAGI.OpenAI.ProjectTextWatermarkingSource? source)
        {
            this.EnabledModelIds = enabledModelIds;
            this.Source = source;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectTextWatermarkingBody" /> class.
        /// </summary>
        public UpdateProjectTextWatermarkingBody()
        {
        }

    }
}