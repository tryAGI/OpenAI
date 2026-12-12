
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A WAV, MP3, M4A, WebM, or Ogg container. Omit `sample_rate`; the container carries its audio metadata.
    /// </summary>
    public sealed partial class BetaEncodedAudioFormatParam
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaEncodedAudioFormatTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.BetaEncodedAudioFormatType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaEncodedAudioFormatParam" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaEncodedAudioFormatParam(
            global::tryAGI.OpenAI.BetaEncodedAudioFormatType type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaEncodedAudioFormatParam" /> class.
        /// </summary>
        public BetaEncodedAudioFormatParam()
        {
        }

    }
}