
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaCreateResponseVariant3
    {
        /// <summary>
        /// Domain-specific access programs to use for this request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_programs")]
        public global::tryAGI.OpenAI.BetaAccessProgramsParam? AccessPrograms { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("storage_routing")]
        public global::tryAGI.OpenAI.BetaStorageRoutingParam? StorageRouting { get; set; }

        /// <summary>
        /// Request level image options.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image")]
        public global::tryAGI.OpenAI.BetaImageOptionsParam? Image { get; set; }

        /// <summary>
        /// Options for prompt caching. Supported for `gpt-5.6` and later models. By default, OpenAI automatically chooses one implicit cache breakpoint. You can add explicit breakpoints to content blocks with `prompt_cache_breakpoint`. Each request can write up to four breakpoints. For cache matching, OpenAI considers up to the latest 80 breakpoints in the conversation, without a content-block lookback limit. Set `mode` to `explicit` to disable the implicit breakpoint. The `ttl` defaults to `30m`. Supported lifetimes depend on the API. See the [prompt caching guide](https://developers.openai.com/api/docs/guides/prompt-caching) for current details.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_cache_options")]
        public global::tryAGI.OpenAI.BetaResponsePromptCacheOptionsParam? PromptCacheOptions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_tier")]
        public global::tryAGI.OpenAI.BetaServiceTierResponsesEnum? ServiceTier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("truncation")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::tryAGI.OpenAI.BetaCreateResponseVariant3Truncation? Truncation { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reasoning")]
        public global::tryAGI.OpenAI.BetaReasoning? Reasoning { get; set; }

        /// <summary>
        /// Text, image, or file inputs to the model, used to generate a response.<br/>
        /// Learn more:<br/>
        /// - [Text inputs and outputs](https://developers.openai.com/api/docs/guides/text)<br/>
        /// - [Image inputs](https://developers.openai.com/api/docs/guides/images-vision)<br/>
        /// - [File inputs](https://developers.openai.com/api/docs/guides/file-inputs)<br/>
        /// - [Conversation state](https://developers.openai.com/api/docs/guides/conversation-state)<br/>
        /// - [Function calling](https://developers.openai.com/api/docs/guides/function-calling)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaInputParamJsonConverter))]
        public global::tryAGI.OpenAI.BetaInputParam? Input { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include")]
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaIncludeEnum>? Include { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parallel_tool_calls")]
        public bool? ParallelToolCalls { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("store")]
        public bool? Store { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("moderation")]
        public global::tryAGI.OpenAI.BetaModerationParam? Moderation { get; set; }

        /// <summary>
        /// Options for background execution on HTTP requests. The `2h` and `8h`<br/>
        /// completion windows require `background: true`, Standard processing,<br/>
        /// and `stream: false` or omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("background_options")]
        public global::tryAGI.OpenAI.BetaBackgroundOptionsParam? BackgroundOptions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream")]
        public bool? Stream { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream_options")]
        public global::tryAGI.OpenAI.BetaResponseStreamOptionsVariant1? StreamOptions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversation")]
        public global::tryAGI.OpenAI.BetaConversationParam? Conversation { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context_management")]
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaContextManagementParam>? ContextManagement { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_output_tokens")]
        public int? MaxOutputTokens { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("multi_agent")]
        public global::tryAGI.OpenAI.BetaMultiAgentParam? MultiAgent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCreateResponseVariant3" /> class.
        /// </summary>
        /// <param name="accessPrograms">
        /// Domain-specific access programs to use for this request.
        /// </param>
        /// <param name="storageRouting"></param>
        /// <param name="image">
        /// Request level image options.
        /// </param>
        /// <param name="promptCacheOptions">
        /// Options for prompt caching. Supported for `gpt-5.6` and later models. By default, OpenAI automatically chooses one implicit cache breakpoint. You can add explicit breakpoints to content blocks with `prompt_cache_breakpoint`. Each request can write up to four breakpoints. For cache matching, OpenAI considers up to the latest 80 breakpoints in the conversation, without a content-block lookback limit. Set `mode` to `explicit` to disable the implicit breakpoint. The `ttl` defaults to `30m`. Supported lifetimes depend on the API. See the [prompt caching guide](https://developers.openai.com/api/docs/guides/prompt-caching) for current details.
        /// </param>
        /// <param name="serviceTier"></param>
        /// <param name="reasoning"></param>
        /// <param name="input">
        /// Text, image, or file inputs to the model, used to generate a response.<br/>
        /// Learn more:<br/>
        /// - [Text inputs and outputs](https://developers.openai.com/api/docs/guides/text)<br/>
        /// - [Image inputs](https://developers.openai.com/api/docs/guides/images-vision)<br/>
        /// - [File inputs](https://developers.openai.com/api/docs/guides/file-inputs)<br/>
        /// - [Conversation state](https://developers.openai.com/api/docs/guides/conversation-state)<br/>
        /// - [Function calling](https://developers.openai.com/api/docs/guides/function-calling)
        /// </param>
        /// <param name="include"></param>
        /// <param name="parallelToolCalls"></param>
        /// <param name="store"></param>
        /// <param name="instructions"></param>
        /// <param name="moderation"></param>
        /// <param name="backgroundOptions">
        /// Options for background execution on HTTP requests. The `2h` and `8h`<br/>
        /// completion windows require `background: true`, Standard processing,<br/>
        /// and `stream: false` or omitted.
        /// </param>
        /// <param name="stream"></param>
        /// <param name="streamOptions"></param>
        /// <param name="conversation"></param>
        /// <param name="contextManagement"></param>
        /// <param name="maxOutputTokens"></param>
        /// <param name="multiAgent"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCreateResponseVariant3(
            global::tryAGI.OpenAI.BetaAccessProgramsParam? accessPrograms,
            global::tryAGI.OpenAI.BetaStorageRoutingParam? storageRouting,
            global::tryAGI.OpenAI.BetaImageOptionsParam? image,
            global::tryAGI.OpenAI.BetaResponsePromptCacheOptionsParam? promptCacheOptions,
            global::tryAGI.OpenAI.BetaServiceTierResponsesEnum? serviceTier,
            global::tryAGI.OpenAI.BetaReasoning? reasoning,
            global::tryAGI.OpenAI.BetaInputParam? input,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaIncludeEnum>? include,
            bool? parallelToolCalls,
            bool? store,
            string? instructions,
            global::tryAGI.OpenAI.BetaModerationParam? moderation,
            global::tryAGI.OpenAI.BetaBackgroundOptionsParam? backgroundOptions,
            bool? stream,
            global::tryAGI.OpenAI.BetaResponseStreamOptionsVariant1? streamOptions,
            global::tryAGI.OpenAI.BetaConversationParam? conversation,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaContextManagementParam>? contextManagement,
            int? maxOutputTokens,
            global::tryAGI.OpenAI.BetaMultiAgentParam? multiAgent)
        {
            this.AccessPrograms = accessPrograms;
            this.StorageRouting = storageRouting;
            this.Image = image;
            this.PromptCacheOptions = promptCacheOptions;
            this.ServiceTier = serviceTier;
            this.Reasoning = reasoning;
            this.Input = input;
            this.Include = include;
            this.ParallelToolCalls = parallelToolCalls;
            this.Store = store;
            this.Instructions = instructions;
            this.Moderation = moderation;
            this.BackgroundOptions = backgroundOptions;
            this.Stream = stream;
            this.StreamOptions = streamOptions;
            this.Conversation = conversation;
            this.ContextManagement = contextManagement;
            this.MaxOutputTokens = maxOutputTokens;
            this.MultiAgent = multiAgent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCreateResponseVariant3" /> class.
        /// </summary>
        public BetaCreateResponseVariant3()
        {
        }

    }
}