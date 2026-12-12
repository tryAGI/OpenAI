
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaReturnedInputAudioFormat
    {
        /// <summary>
        /// The source encoding, such as audio/pcm or audio/wav.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// The source sample rate in Hz for raw audio.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sample_rate")]
        public int? SampleRate { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReturnedInputAudioFormat" /> class.
        /// </summary>
        /// <param name="type">
        /// The source encoding, such as audio/pcm or audio/wav.
        /// </param>
        /// <param name="sampleRate">
        /// The source sample rate in Hz for raw audio.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaReturnedInputAudioFormat(
            string type,
            int? sampleRate)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.SampleRate = sampleRate;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReturnedInputAudioFormat" /> class.
        /// </summary>
        public BetaReturnedInputAudioFormat()
        {
        }

    }
}