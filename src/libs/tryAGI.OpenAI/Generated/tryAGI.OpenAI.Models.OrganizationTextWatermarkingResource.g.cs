
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OrganizationTextWatermarkingResource
    {
        /// <summary>
        /// Default Value: organization.text_watermarking
        /// </summary>
        /// <default>global::tryAGI.OpenAI.OrganizationTextWatermarkingResourceObject.OrganizationTextWatermarking</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.OrganizationTextWatermarkingResourceObjectJsonConverter))]
        public global::tryAGI.OpenAI.OrganizationTextWatermarkingResourceObject Object { get; set; } = global::tryAGI.OpenAI.OrganizationTextWatermarkingResourceObject.OrganizationTextWatermarking;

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
        /// Initializes a new instance of the <see cref="OrganizationTextWatermarkingResource" /> class.
        /// </summary>
        /// <param name="enabledModelIds"></param>
        /// <param name="object">
        /// Default Value: organization.text_watermarking
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationTextWatermarkingResource(
            global::System.Collections.Generic.IList<string> enabledModelIds,
            global::tryAGI.OpenAI.OrganizationTextWatermarkingResourceObject @object = global::tryAGI.OpenAI.OrganizationTextWatermarkingResourceObject.OrganizationTextWatermarking)
        {
            this.Object = @object;
            this.EnabledModelIds = enabledModelIds ?? throw new global::System.ArgumentNullException(nameof(enabledModelIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationTextWatermarkingResource" /> class.
        /// </summary>
        public OrganizationTextWatermarkingResource()
        {
        }

    }
}