
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponseHostedVideoReference
    {
        /// <summary>
        /// Default Value: input_video_reference
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ResponseHostedVideoReferenceType.InputVideoReference</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseHostedVideoReferenceTypeJsonConverter))]
        public global::tryAGI.OpenAI.ResponseHostedVideoReferenceType Type { get; set; } = global::tryAGI.OpenAI.ResponseHostedVideoReferenceType.InputVideoReference;

        /// <summary>
        /// Default Value: server
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ResponseHostedVideoReferenceExecution.Server</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseHostedVideoReferenceExecutionJsonConverter))]
        public global::tryAGI.OpenAI.ResponseHostedVideoReferenceExecution Execution { get; set; } = global::tryAGI.OpenAI.ResponseHostedVideoReferenceExecution.Server;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FileId { get; set; }

        /// <summary>
        /// Marks the exact end of a reusable prompt prefix. When `ttl` is omitted, the breakpoint inherits the request's `prompt_cache_options.ttl`; the boundary is not rounded to a token block.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_cache_breakpoint")]
        public global::tryAGI.OpenAI.PromptCacheBreakpointConfig? PromptCacheBreakpoint { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseHostedVideoReference" /> class.
        /// </summary>
        /// <param name="fileId"></param>
        /// <param name="promptCacheBreakpoint">
        /// Marks the exact end of a reusable prompt prefix. When `ttl` is omitted, the breakpoint inherits the request's `prompt_cache_options.ttl`; the boundary is not rounded to a token block.
        /// </param>
        /// <param name="type">
        /// Default Value: input_video_reference
        /// </param>
        /// <param name="execution">
        /// Default Value: server
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponseHostedVideoReference(
            string fileId,
            global::tryAGI.OpenAI.PromptCacheBreakpointConfig? promptCacheBreakpoint,
            global::tryAGI.OpenAI.ResponseHostedVideoReferenceType type = global::tryAGI.OpenAI.ResponseHostedVideoReferenceType.InputVideoReference,
            global::tryAGI.OpenAI.ResponseHostedVideoReferenceExecution execution = global::tryAGI.OpenAI.ResponseHostedVideoReferenceExecution.Server)
        {
            this.Type = type;
            this.Execution = execution;
            this.FileId = fileId ?? throw new global::System.ArgumentNullException(nameof(fileId));
            this.PromptCacheBreakpoint = promptCacheBreakpoint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseHostedVideoReference" /> class.
        /// </summary>
        public ResponseHostedVideoReference()
        {
        }

        /// <summary>
        /// Creates a new <see cref="ResponseHostedVideoReference"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static ResponseHostedVideoReference FromFileId(string fileId)
        {
            return new ResponseHostedVideoReference
            {
                FileId = fileId,
            };
        }

    }
}