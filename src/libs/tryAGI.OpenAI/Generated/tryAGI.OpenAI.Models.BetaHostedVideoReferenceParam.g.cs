
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// An uploaded video the server reads through the Files API.
    /// </summary>
    public sealed partial class BetaHostedVideoReferenceParam
    {
        /// <summary>
        /// Default Value: input_video_reference
        /// </summary>
        /// <default>"input_video_reference"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "input_video_reference";

        /// <summary>
        /// Default Value: server
        /// </summary>
        /// <default>"server"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        public string Execution { get; set; } = "server";

        /// <summary>
        /// The ID of the uploaded video file, 1 to 64 UTF-8 bytes.<br/>
        /// Example: file-123
        /// </summary>
        /// <example>file-123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FileId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_cache_breakpoint")]
        public global::tryAGI.OpenAI.BetaPromptCacheBreakpointParam? PromptCacheBreakpoint { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaHostedVideoReferenceParam" /> class.
        /// </summary>
        /// <param name="fileId">
        /// The ID of the uploaded video file, 1 to 64 UTF-8 bytes.<br/>
        /// Example: file-123
        /// </param>
        /// <param name="promptCacheBreakpoint"></param>
        /// <param name="type">
        /// Default Value: input_video_reference
        /// </param>
        /// <param name="execution">
        /// Default Value: server
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaHostedVideoReferenceParam(
            string fileId,
            global::tryAGI.OpenAI.BetaPromptCacheBreakpointParam? promptCacheBreakpoint,
            string type = "input_video_reference",
            string execution = "server")
        {
            this.Type = type;
            this.Execution = execution;
            this.FileId = fileId ?? throw new global::System.ArgumentNullException(nameof(fileId));
            this.PromptCacheBreakpoint = promptCacheBreakpoint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaHostedVideoReferenceParam" /> class.
        /// </summary>
        public BetaHostedVideoReferenceParam()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaHostedVideoReferenceParam"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaHostedVideoReferenceParam FromFileId(string fileId)
        {
            return new BetaHostedVideoReferenceParam
            {
                FileId = fileId,
            };
        }

    }
}