
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Parameters for creating a Managed Agents session.
    /// </summary>
    public sealed partial class CreateAgentSessionParams
    {
        /// <summary>
        /// An inline execution environment or a reference to an environment template.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.EnvironmentParamJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.EnvironmentParam Environment { get; set; }

        /// <summary>
        /// Inactivity timeout. Send null to disable expiration. If session expiration is unavailable, omit this field. Even null is rejected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_after")]
        public global::tryAGI.OpenAI.SessionExpirationParam? ExpiresAfter { get; set; }

        /// <summary>
        /// Action review mode. Omit to use none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("review")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.SessionReviewParamJsonConverter))]
        public global::tryAGI.OpenAI.SessionReviewParam? Review { get; set; }

        /// <summary>
        /// Optional spending limit in USD cents. Omission or null creates an unlimited session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spend_control")]
        public global::tryAGI.OpenAI.SessionBudgetControlParams? SpendControl { get; set; }

        /// <summary>
        /// Up to 16 string key-value pairs, with keys up to 64 and values up to 512 characters. Omission or null defaults to an empty map.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::System.Collections.Generic.Dictionary<string, string>? Metadata { get; set; }

        /// <summary>
        /// Agent configuration. With `agent_id`, supplied fields override the saved agent for this session. Without `agent_id`, `model` is required.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::tryAGI.OpenAI.SessionAgentConfigParam? Agent { get; set; }

        /// <summary>
        /// The ID of a saved reusable agent. Omit `agent` to use its configuration unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_id")]
        public string? AgentId { get; set; }

        /// <summary>
        /// The IDs of vaults made available to the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vault_ids")]
        public global::System.Collections.Generic.IList<string>? VaultIds { get; set; }

        /// <summary>
        /// Initial input to submit when the session is created. A string is shorthand for a single user message. Required when `environment.type` is `none`, or when `stream` is `true` for an environment that is not `self_hosted`; optional for self-hosted and non-streaming execution environments.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        public global::tryAGI.OpenAI.CreateSessionInputParam? Input { get; set; }

        /// <summary>
        /// Cyber access program for all turns in this session. Omit to use the model default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_programs")]
        public global::tryAGI.OpenAI.AccessProgramsParam2? AccessPrograms { get; set; }

        /// <summary>
        /// Default prompt cache lifetime for turns in this session. Omit to use the model default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_cache_options")]
        public global::tryAGI.OpenAI.PromptCacheOptionsParam2? PromptCacheOptions { get; set; }

        /// <summary>
        /// Whether to stream session events as server-sent events. Defaults to `false`.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream")]
        public bool? Stream { get; set; }

        /// <summary>
        /// Options for the event stream. Only allowed when `stream` is `true`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream_options")]
        public global::tryAGI.OpenAI.SessionStreamOptionsParam? StreamOptions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentSessionParams" /> class.
        /// </summary>
        /// <param name="environment">
        /// An inline execution environment or a reference to an environment template.
        /// </param>
        /// <param name="expiresAfter">
        /// Inactivity timeout. Send null to disable expiration. If session expiration is unavailable, omit this field. Even null is rejected.
        /// </param>
        /// <param name="review">
        /// Action review mode. Omit to use none.
        /// </param>
        /// <param name="spendControl">
        /// Optional spending limit in USD cents. Omission or null creates an unlimited session.
        /// </param>
        /// <param name="metadata">
        /// Up to 16 string key-value pairs, with keys up to 64 and values up to 512 characters. Omission or null defaults to an empty map.
        /// </param>
        /// <param name="agent">
        /// Agent configuration. With `agent_id`, supplied fields override the saved agent for this session. Without `agent_id`, `model` is required.
        /// </param>
        /// <param name="agentId">
        /// The ID of a saved reusable agent. Omit `agent` to use its configuration unchanged.
        /// </param>
        /// <param name="vaultIds">
        /// The IDs of vaults made available to the session.
        /// </param>
        /// <param name="input">
        /// Initial input to submit when the session is created. A string is shorthand for a single user message. Required when `environment.type` is `none`, or when `stream` is `true` for an environment that is not `self_hosted`; optional for self-hosted and non-streaming execution environments.
        /// </param>
        /// <param name="accessPrograms">
        /// Cyber access program for all turns in this session. Omit to use the model default.
        /// </param>
        /// <param name="promptCacheOptions">
        /// Default prompt cache lifetime for turns in this session. Omit to use the model default.
        /// </param>
        /// <param name="stream">
        /// Whether to stream session events as server-sent events. Defaults to `false`.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="streamOptions">
        /// Options for the event stream. Only allowed when `stream` is `true`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAgentSessionParams(
            global::tryAGI.OpenAI.EnvironmentParam environment,
            global::tryAGI.OpenAI.SessionExpirationParam? expiresAfter,
            global::tryAGI.OpenAI.SessionReviewParam? review,
            global::tryAGI.OpenAI.SessionBudgetControlParams? spendControl,
            global::System.Collections.Generic.Dictionary<string, string>? metadata,
            global::tryAGI.OpenAI.SessionAgentConfigParam? agent,
            string? agentId,
            global::System.Collections.Generic.IList<string>? vaultIds,
            global::tryAGI.OpenAI.CreateSessionInputParam? input,
            global::tryAGI.OpenAI.AccessProgramsParam2? accessPrograms,
            global::tryAGI.OpenAI.PromptCacheOptionsParam2? promptCacheOptions,
            bool? stream,
            global::tryAGI.OpenAI.SessionStreamOptionsParam? streamOptions)
        {
            this.Environment = environment;
            this.ExpiresAfter = expiresAfter;
            this.Review = review;
            this.SpendControl = spendControl;
            this.Metadata = metadata;
            this.Agent = agent;
            this.AgentId = agentId;
            this.VaultIds = vaultIds;
            this.Input = input;
            this.AccessPrograms = accessPrograms;
            this.PromptCacheOptions = promptCacheOptions;
            this.Stream = stream;
            this.StreamOptions = streamOptions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAgentSessionParams" /> class.
        /// </summary>
        public CreateAgentSessionParams()
        {
        }

    }
}