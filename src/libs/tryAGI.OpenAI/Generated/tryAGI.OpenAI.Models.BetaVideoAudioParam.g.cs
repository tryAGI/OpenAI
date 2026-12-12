
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaVideoAudioParam
    {
        /// <summary>
        /// The recording's start time in source seconds. For a client-executed read, match the requested start. A server read may start at the first available sample.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double StartSeconds { get; set; }

        /// <summary>
        /// For a client read, supply one WAV or M4A recording at least 12.5 milliseconds long as an inline base64 data URL. When replaying a server read, pass back the original `audio/pcm` data URL unchanged. It contains mono 24 kHz PCM16 audio.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AudioUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoAudioParam" /> class.
        /// </summary>
        /// <param name="startSeconds">
        /// The recording's start time in source seconds. For a client-executed read, match the requested start. A server read may start at the first available sample.
        /// </param>
        /// <param name="audioUrl">
        /// For a client read, supply one WAV or M4A recording at least 12.5 milliseconds long as an inline base64 data URL. When replaying a server read, pass back the original `audio/pcm` data URL unchanged. It contains mono 24 kHz PCM16 audio.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaVideoAudioParam(
            double startSeconds,
            string audioUrl)
        {
            this.StartSeconds = startSeconds;
            this.AudioUrl = audioUrl ?? throw new global::System.ArgumentNullException(nameof(audioUrl));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoAudioParam" /> class.
        /// </summary>
        public BetaVideoAudioParam()
        {
        }

    }
}