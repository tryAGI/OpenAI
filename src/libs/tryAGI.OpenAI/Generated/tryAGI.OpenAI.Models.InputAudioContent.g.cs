
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Native Responses audio input for a user message. Supply exactly one of audio_url or file_id. Container formats may omit format; raw PCM requires a mono signed 16-bit little-endian source and its actual sample rate.
    /// </summary>
    public sealed partial class InputAudioContent
    {
        /// <summary>
        /// Default Value: input_audio
        /// </summary>
        /// <default>global::tryAGI.OpenAI.InputAudioContentType.InputAudio</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.InputAudioContentTypeJsonConverter))]
        public global::tryAGI.OpenAI.InputAudioContentType Type { get; set; } = global::tryAGI.OpenAI.InputAudioContentType.InputAudio;

        /// <summary>
        /// Base64 data URL, not a remote URL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_url")]
        public string? AudioUrl { get; set; }

        /// <summary>
        /// Uploaded audio file ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_id")]
        public string? FileId { get; set; }

        /// <summary>
        /// Source format. sample_rate is required only for raw PCM.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        public global::tryAGI.OpenAI.ResponseInputAudioFormat? Format { get; set; }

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
        /// Initializes a new instance of the <see cref="InputAudioContent" /> class.
        /// </summary>
        /// <param name="audioUrl">
        /// Base64 data URL, not a remote URL.
        /// </param>
        /// <param name="fileId">
        /// Uploaded audio file ID.
        /// </param>
        /// <param name="format">
        /// Source format. sample_rate is required only for raw PCM.
        /// </param>
        /// <param name="promptCacheBreakpoint">
        /// Marks the exact end of a reusable prompt prefix. When `ttl` is omitted, the breakpoint inherits the request's `prompt_cache_options.ttl`; the boundary is not rounded to a token block.
        /// </param>
        /// <param name="type">
        /// Default Value: input_audio
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InputAudioContent(
            string? audioUrl,
            string? fileId,
            global::tryAGI.OpenAI.ResponseInputAudioFormat? format,
            global::tryAGI.OpenAI.PromptCacheBreakpointConfig? promptCacheBreakpoint,
            global::tryAGI.OpenAI.InputAudioContentType type = global::tryAGI.OpenAI.InputAudioContentType.InputAudio)
        {
            this.Type = type;
            this.AudioUrl = audioUrl;
            this.FileId = fileId;
            this.Format = format;
            this.PromptCacheBreakpoint = promptCacheBreakpoint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InputAudioContent" /> class.
        /// </summary>
        public InputAudioContent()
        {
        }

    }
}