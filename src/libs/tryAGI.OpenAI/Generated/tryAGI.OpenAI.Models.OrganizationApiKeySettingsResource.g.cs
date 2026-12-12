
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OrganizationApiKeySettingsResource
    {
        /// <summary>
        /// Default Value: organization.api_key_settings
        /// </summary>
        /// <default>global::tryAGI.OpenAI.OrganizationApiKeySettingsResourceObject.OrganizationApiKeySettings</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.OrganizationApiKeySettingsResourceObjectJsonConverter))]
        public global::tryAGI.OpenAI.OrganizationApiKeySettingsResourceObject Object { get; set; } = global::tryAGI.OpenAI.OrganizationApiKeySettingsResourceObject.OrganizationApiKeySettings;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("creation")]
        public global::tryAGI.OpenAI.ApiKeyCreationSettings? Creation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationApiKeySettingsResource" /> class.
        /// </summary>
        /// <param name="creation"></param>
        /// <param name="object">
        /// Default Value: organization.api_key_settings
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationApiKeySettingsResource(
            global::tryAGI.OpenAI.ApiKeyCreationSettings? creation,
            global::tryAGI.OpenAI.OrganizationApiKeySettingsResourceObject @object = global::tryAGI.OpenAI.OrganizationApiKeySettingsResourceObject.OrganizationApiKeySettings)
        {
            this.Object = @object;
            this.Creation = creation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationApiKeySettingsResource" /> class.
        /// </summary>
        public OrganizationApiKeySettingsResource()
        {
        }

    }
}