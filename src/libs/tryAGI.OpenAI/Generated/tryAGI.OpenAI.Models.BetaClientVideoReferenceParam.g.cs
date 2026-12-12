
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A video the client reads locally.
    /// </summary>
    public sealed partial class BetaClientVideoReferenceParam
    {
        /// <summary>
        /// Default Value: input_video_reference
        /// </summary>
        /// <default>"input_video_reference"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "input_video_reference";

        /// <summary>
        /// Default Value: client
        /// </summary>
        /// <default>"client"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        public string Execution { get; set; } = "client";

        /// <summary>
        /// The client video ID, 1 to 64 UTF-8 bytes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VideoId { get; set; }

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
        /// Initializes a new instance of the <see cref="BetaClientVideoReferenceParam" /> class.
        /// </summary>
        /// <param name="videoId">
        /// The client video ID, 1 to 64 UTF-8 bytes.
        /// </param>
        /// <param name="promptCacheBreakpoint"></param>
        /// <param name="type">
        /// Default Value: input_video_reference
        /// </param>
        /// <param name="execution">
        /// Default Value: client
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClientVideoReferenceParam(
            string videoId,
            global::tryAGI.OpenAI.BetaPromptCacheBreakpointParam? promptCacheBreakpoint,
            string type = "input_video_reference",
            string execution = "client")
        {
            this.Type = type;
            this.Execution = execution;
            this.VideoId = videoId ?? throw new global::System.ArgumentNullException(nameof(videoId));
            this.PromptCacheBreakpoint = promptCacheBreakpoint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClientVideoReferenceParam" /> class.
        /// </summary>
        public BetaClientVideoReferenceParam()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaClientVideoReferenceParam"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaClientVideoReferenceParam FromVideoId(string videoId)
        {
            return new BetaClientVideoReferenceParam
            {
                VideoId = videoId,
            };
        }

    }
}