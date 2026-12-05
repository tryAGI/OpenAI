
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Represents an individual API key in a project.
    /// </summary>
    public sealed partial class ProjectApiKey
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_limit")]
        public global::tryAGI.OpenAI.ApiKeySpendLimitBody? SpendLimit { get; set; }

        /// <summary>
        /// The object type, which is always `organization.project.api_key`
        /// </summary>
        /// <default>"organization.project.api_key"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string Object { get; set; } = "organization.project.api_key";

        /// <summary>
        /// The redacted value of the API key
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redacted_value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RedactedValue { get; set; }

        /// <summary>
        /// The name of the API key
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The Unix timestamp (in seconds) of when the API key was created
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ProjectApiKeyStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ProjectApiKeyStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deleted_at")]
        public int? DeletedAt { get; set; }

        /// <summary>
        /// The Unix timestamp (in seconds) when the API key expires, or null if it does not expire.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public int? ExpiresAt { get; set; }

        /// <summary>
        /// The Unix timestamp (in seconds) of when the API key was last used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_used_at")]
        public int? LastUsedAt { get; set; }

        /// <summary>
        /// The identifier, which can be referenced in API endpoints
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Whether the API key's owner currently has effective access to the project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("owner_project_access")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ProjectApiKeyOwnerProjectAccessJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ProjectApiKeyOwnerProjectAccess OwnerProjectAccess { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("owner")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ProjectApiKeyOwner Owner { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectApiKey" /> class.
        /// </summary>
        /// <param name="redactedValue">
        /// The redacted value of the API key
        /// </param>
        /// <param name="name">
        /// The name of the API key
        /// </param>
        /// <param name="createdAt">
        /// The Unix timestamp (in seconds) of when the API key was created
        /// </param>
        /// <param name="status"></param>
        /// <param name="id">
        /// The identifier, which can be referenced in API endpoints
        /// </param>
        /// <param name="ownerProjectAccess">
        /// Whether the API key's owner currently has effective access to the project.
        /// </param>
        /// <param name="owner"></param>
        /// <param name="spendLimit"></param>
        /// <param name="deletedAt"></param>
        /// <param name="expiresAt">
        /// The Unix timestamp (in seconds) when the API key expires, or null if it does not expire.
        /// </param>
        /// <param name="lastUsedAt">
        /// The Unix timestamp (in seconds) of when the API key was last used.
        /// </param>
        /// <param name="object">
        /// The object type, which is always `organization.project.api_key`
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectApiKey(
            string redactedValue,
            string name,
            int createdAt,
            global::tryAGI.OpenAI.ProjectApiKeyStatus status,
            string id,
            global::tryAGI.OpenAI.ProjectApiKeyOwnerProjectAccess ownerProjectAccess,
            global::tryAGI.OpenAI.ProjectApiKeyOwner owner,
            global::tryAGI.OpenAI.ApiKeySpendLimitBody? spendLimit,
            int? deletedAt,
            int? expiresAt,
            int? lastUsedAt,
            string @object = "organization.project.api_key")
        {
            this.SpendLimit = spendLimit;
            this.Object = @object;
            this.RedactedValue = redactedValue ?? throw new global::System.ArgumentNullException(nameof(redactedValue));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.CreatedAt = createdAt;
            this.Status = status;
            this.DeletedAt = deletedAt;
            this.ExpiresAt = expiresAt;
            this.LastUsedAt = lastUsedAt;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.OwnerProjectAccess = ownerProjectAccess;
            this.Owner = owner ?? throw new global::System.ArgumentNullException(nameof(owner));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectApiKey" /> class.
        /// </summary>
        public ProjectApiKey()
        {
        }

    }
}