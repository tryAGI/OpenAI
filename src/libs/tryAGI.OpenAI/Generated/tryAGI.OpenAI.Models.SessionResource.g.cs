
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A Managed Agents session.
    /// </summary>
    public sealed partial class SessionResource
    {
        /// <summary>
        /// Access programs explicitly selected for this session. Omitted when the session uses the model default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_programs")]
        public global::tryAGI.OpenAI.AccessProgramsResource? AccessPrograms { get; set; }

        /// <summary>
        /// Default prompt cache lifetime for turns in this session, when configured.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_cache_options")]
        public global::tryAGI.OpenAI.PromptCacheOptionsResource? PromptCacheOptions { get; set; }

        /// <summary>
        /// Review applied to eligible actions in this session. Omitted when review is none and automatic review is not enabled. Omission means none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("review")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.SessionReviewResourceJsonConverter))]
        public global::tryAGI.OpenAI.SessionReviewResource? Review { get; set; }

        /// <summary>
        /// Spending limit and best-effort consumption, in USD cents. The limit is null for an unlimited session. Consumption is null when unavailable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_control")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.SessionBudgetControlResource SpendControl { get; set; }

        /// <summary>
        /// Custom string key-value pairs attached to the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Metadata { get; set; }

        /// <summary>
        /// The ID of the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The object type. Always `agent.session`.<br/>
        /// Default Value: agent.session
        /// </summary>
        /// <default>"agent.session"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string Object { get; set; } = "agent.session";

        /// <summary>
        /// The Unix timestamp, in seconds, when the session was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.UnixTimestampJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// The Unix timestamp, in seconds, when the session was last active.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_active_at")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.UnixTimestampJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTimeOffset LastActiveAt { get; set; }

        /// <summary>
        /// Inactivity timeout, or null if the session does not expire.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_after")]
        public global::tryAGI.OpenAI.SessionExpirationResource? ExpiresAfter { get; set; }

        /// <summary>
        /// The current status of the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.SessionStatusResourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.SessionStatusResource Status { get; set; }

        /// <summary>
        /// Actions that must be completed before the session can continue.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("required_actions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionRequiredActionResource> RequiredActions { get; set; }

        /// <summary>
        /// The error that caused the session to fail, if any.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        /// The agent running in the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.SessionAgentResource Agent { get; set; }

        /// <summary>
        /// The execution environment for the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.EnvironmentResourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.EnvironmentResource Environment { get; set; }

        /// <summary>
        /// The IDs of vaults made available to the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vault_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> VaultIds { get; set; }

        /// <summary>
        /// Best-effort token usage for the session, including its subagents, or null if unknown. Recorded usage may change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::tryAGI.OpenAI.TokenUsageResource? Usage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionResource" /> class.
        /// </summary>
        /// <param name="spendControl">
        /// Spending limit and best-effort consumption, in USD cents. The limit is null for an unlimited session. Consumption is null when unavailable.
        /// </param>
        /// <param name="metadata">
        /// Custom string key-value pairs attached to the session.
        /// </param>
        /// <param name="id">
        /// The ID of the session.
        /// </param>
        /// <param name="createdAt">
        /// The Unix timestamp, in seconds, when the session was created.
        /// </param>
        /// <param name="lastActiveAt">
        /// The Unix timestamp, in seconds, when the session was last active.
        /// </param>
        /// <param name="status">
        /// The current status of the session.
        /// </param>
        /// <param name="requiredActions">
        /// Actions that must be completed before the session can continue.
        /// </param>
        /// <param name="agent">
        /// The agent running in the session.
        /// </param>
        /// <param name="environment">
        /// The execution environment for the session.
        /// </param>
        /// <param name="vaultIds">
        /// The IDs of vaults made available to the session.
        /// </param>
        /// <param name="accessPrograms">
        /// Access programs explicitly selected for this session. Omitted when the session uses the model default.
        /// </param>
        /// <param name="promptCacheOptions">
        /// Default prompt cache lifetime for turns in this session, when configured.
        /// </param>
        /// <param name="review">
        /// Review applied to eligible actions in this session. Omitted when review is none and automatic review is not enabled. Omission means none.
        /// </param>
        /// <param name="expiresAfter">
        /// Inactivity timeout, or null if the session does not expire.
        /// </param>
        /// <param name="error">
        /// The error that caused the session to fail, if any.
        /// </param>
        /// <param name="usage">
        /// Best-effort token usage for the session, including its subagents, or null if unknown. Recorded usage may change.
        /// </param>
        /// <param name="object">
        /// The object type. Always `agent.session`.<br/>
        /// Default Value: agent.session
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SessionResource(
            global::tryAGI.OpenAI.SessionBudgetControlResource spendControl,
            global::System.Collections.Generic.Dictionary<string, string> metadata,
            string id,
            global::System.DateTimeOffset createdAt,
            global::System.DateTimeOffset lastActiveAt,
            global::tryAGI.OpenAI.SessionStatusResource status,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SessionRequiredActionResource> requiredActions,
            global::tryAGI.OpenAI.SessionAgentResource agent,
            global::tryAGI.OpenAI.EnvironmentResource environment,
            global::System.Collections.Generic.IList<string> vaultIds,
            global::tryAGI.OpenAI.AccessProgramsResource? accessPrograms,
            global::tryAGI.OpenAI.PromptCacheOptionsResource? promptCacheOptions,
            global::tryAGI.OpenAI.SessionReviewResource? review,
            global::tryAGI.OpenAI.SessionExpirationResource? expiresAfter,
            string? error,
            global::tryAGI.OpenAI.TokenUsageResource? usage,
            string @object = "agent.session")
        {
            this.AccessPrograms = accessPrograms;
            this.PromptCacheOptions = promptCacheOptions;
            this.Review = review;
            this.SpendControl = spendControl ?? throw new global::System.ArgumentNullException(nameof(spendControl));
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Object = @object;
            this.CreatedAt = createdAt;
            this.LastActiveAt = lastActiveAt;
            this.ExpiresAfter = expiresAfter;
            this.Status = status;
            this.RequiredActions = requiredActions ?? throw new global::System.ArgumentNullException(nameof(requiredActions));
            this.Error = error;
            this.Agent = agent ?? throw new global::System.ArgumentNullException(nameof(agent));
            this.Environment = environment;
            this.VaultIds = vaultIds ?? throw new global::System.ArgumentNullException(nameof(vaultIds));
            this.Usage = usage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionResource" /> class.
        /// </summary>
        public SessionResource()
        {
        }

    }
}