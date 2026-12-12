
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ApiKeyCreationSettings
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_owned_project_keys")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ApiKeyCreationAllowance UserOwnedProjectKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_account_keys")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ApiKeyCreationAllowance ServiceAccountKeys { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyCreationSettings" /> class.
        /// </summary>
        /// <param name="userOwnedProjectKeys"></param>
        /// <param name="serviceAccountKeys"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiKeyCreationSettings(
            global::tryAGI.OpenAI.ApiKeyCreationAllowance userOwnedProjectKeys,
            global::tryAGI.OpenAI.ApiKeyCreationAllowance serviceAccountKeys)
        {
            this.UserOwnedProjectKeys = userOwnedProjectKeys ?? throw new global::System.ArgumentNullException(nameof(userOwnedProjectKeys));
            this.ServiceAccountKeys = serviceAccountKeys ?? throw new global::System.ArgumentNullException(nameof(serviceAccountKeys));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyCreationSettings" /> class.
        /// </summary>
        public ApiKeyCreationSettings()
        {
        }

    }
}