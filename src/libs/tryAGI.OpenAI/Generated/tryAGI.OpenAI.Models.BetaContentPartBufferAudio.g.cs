
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Declares the format of the audio that will be appended to a buffer. Encoded<br/>
    /// chunks must concatenate into a single valid file; raw chunks must concatenate<br/>
    /// into valid samples in the declared format.
    /// </summary>
    public sealed partial class BetaContentPartBufferAudio
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaContentPartBufferAudioTypeJsonConverter))]
        public global::tryAGI.OpenAI.BetaContentPartBufferAudioType Type { get; set; }

        /// <summary>
        /// Audio format. For WAV, MP3, M4A, WebM, and Ogg, omit `sample_rate`. For raw PCM, use `audio/pcm` with an integer `sample_rate` from 8,000 to 48,000 Hz. Raw PCM must be mono, signed 16-bit little-endian.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaInputAudioFormatJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.BetaInputAudioFormat Format { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaContentPartBufferAudio" /> class.
        /// </summary>
        /// <param name="format">
        /// Audio format. For WAV, MP3, M4A, WebM, and Ogg, omit `sample_rate`. For raw PCM, use `audio/pcm` with an integer `sample_rate` from 8,000 to 48,000 Hz. Raw PCM must be mono, signed 16-bit little-endian.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaContentPartBufferAudio(
            global::tryAGI.OpenAI.BetaInputAudioFormat format,
            global::tryAGI.OpenAI.BetaContentPartBufferAudioType type)
        {
            this.Type = type;
            this.Format = format;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaContentPartBufferAudio" /> class.
        /// </summary>
        public BetaContentPartBufferAudio()
        {
        }

    }
}