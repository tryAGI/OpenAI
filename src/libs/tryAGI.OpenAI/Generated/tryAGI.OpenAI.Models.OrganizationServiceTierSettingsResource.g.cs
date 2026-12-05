
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OrganizationServiceTierSettingsResource
    {
        /// <summary>
        /// Default Value: organization.service_tier_settings
        /// </summary>
        /// <default>global::tryAGI.OpenAI.OrganizationServiceTierSettingsResourceObject.OrganizationServiceTierSettings</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.OrganizationServiceTierSettingsResourceObjectJsonConverter))]
        public global::tryAGI.OpenAI.OrganizationServiceTierSettingsResourceObject Object { get; set; } = global::tryAGI.OpenAI.OrganizationServiceTierSettingsResourceObject.OrganizationServiceTierSettings;

        /// <summary>
        /// Additional service tiers that requests in this organization can use. Use `"all"` to allow current and future tiers, or `[]` to allow only Standard. Project settings and tier eligibility still apply.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled_tiers")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.OneOfJsonConverter<global::tryAGI.OpenAI.OrganizationServiceTierSettingsResourceEnabledTiers?, global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ProjectOptionalServiceTier>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.OneOf<global::tryAGI.OpenAI.OrganizationServiceTierSettingsResourceEnabledTiers?, global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ProjectOptionalServiceTier>> EnabledTiers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationServiceTierSettingsResource" /> class.
        /// </summary>
        /// <param name="enabledTiers">
        /// Additional service tiers that requests in this organization can use. Use `"all"` to allow current and future tiers, or `[]` to allow only Standard. Project settings and tier eligibility still apply.
        /// </param>
        /// <param name="object">
        /// Default Value: organization.service_tier_settings
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationServiceTierSettingsResource(
            global::tryAGI.OpenAI.OneOf<global::tryAGI.OpenAI.OrganizationServiceTierSettingsResourceEnabledTiers?, global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ProjectOptionalServiceTier>> enabledTiers,
            global::tryAGI.OpenAI.OrganizationServiceTierSettingsResourceObject @object = global::tryAGI.OpenAI.OrganizationServiceTierSettingsResourceObject.OrganizationServiceTierSettings)
        {
            this.Object = @object;
            this.EnabledTiers = enabledTiers;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationServiceTierSettingsResource" /> class.
        /// </summary>
        public OrganizationServiceTierSettingsResource()
        {
        }

    }
}