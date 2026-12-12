
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// An audio input in a user message, supplied as a base64 data URL. The complete clip must be at most 20 minutes and its data URL at most 50 MiB, including the prefix and base64 payload. Remote URLs are not supported. Container formats may omit `format`; raw PCM requires it.
    /// </summary>
    public sealed partial class BetaInputAudioUrlParam
    {
        /// <summary>
        /// The type of the input item. Always `input_audio`.<br/>
        /// Default Value: input_audio
        /// </summary>
        /// <default>"input_audio"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "input_audio";

        /// <summary>
        /// A base64-encoded audio file in a data URL. Remote URLs are not supported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AudioUrl { get; set; }

        /// <summary>
        /// Audio format. For WAV, MP3, M4A, WebM, and Ogg, omit `sample_rate`. For raw PCM, use `audio/pcm` with an integer `sample_rate` from 8,000 to 48,000 Hz. Raw PCM must be mono, signed 16-bit little-endian.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaInputAudioFormatJsonConverter))]
        public global::tryAGI.OpenAI.BetaInputAudioFormat? Format { get; set; }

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
        /// Initializes a new instance of the <see cref="BetaInputAudioUrlParam" /> class.
        /// </summary>
        /// <param name="audioUrl">
        /// A base64-encoded audio file in a data URL. Remote URLs are not supported.
        /// </param>
        /// <param name="format">
        /// Audio format. For WAV, MP3, M4A, WebM, and Ogg, omit `sample_rate`. For raw PCM, use `audio/pcm` with an integer `sample_rate` from 8,000 to 48,000 Hz. Raw PCM must be mono, signed 16-bit little-endian.
        /// </param>
        /// <param name="promptCacheBreakpoint"></param>
        /// <param name="type">
        /// The type of the input item. Always `input_audio`.<br/>
        /// Default Value: input_audio
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaInputAudioUrlParam(
            string audioUrl,
            global::tryAGI.OpenAI.BetaInputAudioFormat? format,
            global::tryAGI.OpenAI.BetaPromptCacheBreakpointParam? promptCacheBreakpoint,
            string type = "input_audio")
        {
            this.Type = type;
            this.AudioUrl = audioUrl ?? throw new global::System.ArgumentNullException(nameof(audioUrl));
            this.Format = format;
            this.PromptCacheBreakpoint = promptCacheBreakpoint;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaInputAudioUrlParam" /> class.
        /// </summary>
        public BetaInputAudioUrlParam()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaInputAudioUrlParam"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaInputAudioUrlParam FromAudioUrl(string audioUrl)
        {
            return new BetaInputAudioUrlParam
            {
                AudioUrl = audioUrl,
            };
        }

    }
}