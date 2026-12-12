
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProjectTextWatermarkingResource
    {
        /// <summary>
        /// Default Value: project.text_watermarking
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ProjectTextWatermarkingResourceObject.ProjectTextWatermarking</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ProjectTextWatermarkingResourceObjectJsonConverter))]
        public global::tryAGI.OpenAI.ProjectTextWatermarkingResourceObject Object { get; set; } = global::tryAGI.OpenAI.ProjectTextWatermarkingResourceObject.ProjectTextWatermarking;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ProjectTextWatermarkingSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ProjectTextWatermarkingSource Source { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled_model_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> EnabledModelIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectTextWatermarkingResource" /> class.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="enabledModelIds"></param>
        /// <param name="object">
        /// Default Value: project.text_watermarking
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectTextWatermarkingResource(
            global::tryAGI.OpenAI.ProjectTextWatermarkingSource source,
            global::System.Collections.Generic.IList<string> enabledModelIds,
            global::tryAGI.OpenAI.ProjectTextWatermarkingResourceObject @object = global::tryAGI.OpenAI.ProjectTextWatermarkingResourceObject.ProjectTextWatermarking)
        {
            this.Object = @object;
            this.Source = source;
            this.EnabledModelIds = enabledModelIds ?? throw new global::System.ArgumentNullException(nameof(enabledModelIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectTextWatermarkingResource" /> class.
        /// </summary>
        public ProjectTextWatermarkingResource()
        {
        }

    }
}