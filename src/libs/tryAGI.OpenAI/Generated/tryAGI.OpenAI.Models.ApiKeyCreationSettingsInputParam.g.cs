
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ApiKeyCreationSettingsInputParam
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_owned_project_keys")]
        public global::tryAGI.OpenAI.ApiKeyCreationAllowanceInputParam? UserOwnedProjectKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_account_keys")]
        public global::tryAGI.OpenAI.ApiKeyCreationAllowanceInputParam? ServiceAccountKeys { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyCreationSettingsInputParam" /> class.
        /// </summary>
        /// <param name="userOwnedProjectKeys"></param>
        /// <param name="serviceAccountKeys"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiKeyCreationSettingsInputParam(
            global::tryAGI.OpenAI.ApiKeyCreationAllowanceInputParam? userOwnedProjectKeys,
            global::tryAGI.OpenAI.ApiKeyCreationAllowanceInputParam? serviceAccountKeys)
        {
            this.UserOwnedProjectKeys = userOwnedProjectKeys;
            this.ServiceAccountKeys = serviceAccountKeys;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyCreationSettingsInputParam" /> class.
        /// </summary>
        public ApiKeyCreationSettingsInputParam()
        {
        }

    }
}