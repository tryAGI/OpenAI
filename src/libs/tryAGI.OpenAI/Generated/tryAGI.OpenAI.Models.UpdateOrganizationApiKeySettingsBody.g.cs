
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateOrganizationApiKeySettingsBody
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("creation")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ApiKeyCreationSettingsInputParam Creation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOrganizationApiKeySettingsBody" /> class.
        /// </summary>
        /// <param name="creation"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateOrganizationApiKeySettingsBody(
            global::tryAGI.OpenAI.ApiKeyCreationSettingsInputParam creation)
        {
            this.Creation = creation ?? throw new global::System.ArgumentNullException(nameof(creation));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOrganizationApiKeySettingsBody" /> class.
        /// </summary>
        public UpdateOrganizationApiKeySettingsBody()
        {
        }

    }
}