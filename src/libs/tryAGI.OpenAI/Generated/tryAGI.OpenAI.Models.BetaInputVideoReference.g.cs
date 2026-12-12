
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A stored video reference with its resolved execution mode and source ID.
    /// </summary>
    public sealed partial class BetaInputVideoReference
    {
        /// <summary>
        /// Default Value: input_video_reference
        /// </summary>
        /// <default>"input_video_reference"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "input_video_reference";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaVideoExecutionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.BetaVideoExecution Execution { get; set; }

        /// <summary>
        /// The local identifier returned for client execution.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_id")]
        public string? VideoId { get; set; }

        /// <summary>
        /// The uploaded file ID returned for server execution.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_id")]
        public string? FileId { get; set; }

        /// <summary>
        /// Marks the exact end of a reusable prompt prefix. When `ttl` is omitted, the breakpoint inherits the request's `prompt_cache_options.ttl`; the boundary is not rounded to a token block.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_cache_breakpoint")]
        public global::tryAGI.OpenAI.BetaPromptCacheBreakpointConfig? PromptCacheBreakpoint { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaInputVideoReference" /> class.
        /// </summary>
        /// <param name="execution"></param>
        /// <param name="videoId">
        /// The local identifier returned for client execution.
        /// </param>
        /// <param name="fileId">
        /// The uploaded file ID returned for server execution.
        /// </param>
        /// <param name="promptCacheBreakpoint">
        /// Marks the exact end of a reusable prompt prefix. When `ttl` is omitted, the breakpoint inherits the request's `prompt_cache_options.ttl`; the boundary is not rounded to a token block.
        /// </param>
        /// <param name="type">
        /// Default Value: input_video_reference
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaInputVideoReference(
            global::tryAGI.OpenAI.BetaVideoExecution execution,
            string? videoId,
            string? fileId,
            global::tryAGI.OpenAI.BetaPromptCacheBreakpointConfig? promptCacheBreakpoint,
            string type = "input_video_reference")
        {
            this.Type = type;
            this.Execution = execution;
            this.VideoId = videoId;
            this.FileId = fileId;
            this.PromptCacheBreakpoint = promptCacheBreakpoint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaInputVideoReference" /> class.
        /// </summary>
        public BetaInputVideoReference()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaInputVideoReference"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaInputVideoReference FromExecution(global::tryAGI.OpenAI.BetaVideoExecution execution)
        {
            return new BetaInputVideoReference
            {
                Execution = execution,
            };
        }

    }
}