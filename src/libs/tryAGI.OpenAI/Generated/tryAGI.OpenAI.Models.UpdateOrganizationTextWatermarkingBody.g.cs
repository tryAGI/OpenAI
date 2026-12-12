
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateOrganizationTextWatermarkingBody
    {
        /// <summary>
        /// Replace the selected model IDs. An empty list disables watermarking. Accepts at most 100 distinct model IDs; duplicates are ignored.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled_model_ids")]
        public global::System.Collections.Generic.IList<string>? EnabledModelIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOrganizationTextWatermarkingBody" /> class.
        /// </summary>
        /// <param name="enabledModelIds">
        /// Replace the selected model IDs. An empty list disables watermarking. Accepts at most 100 distinct model IDs; duplicates are ignored.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateOrganizationTextWatermarkingBody(
            global::System.Collections.Generic.IList<string>? enabledModelIds)
        {
            this.EnabledModelIds = enabledModelIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOrganizationTextWatermarkingBody" /> class.
        /// </summary>
        public UpdateOrganizationTextWatermarkingBody()
        {
        }

    }
}