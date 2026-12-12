
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Headerless mono, signed 16-bit little-endian PCM. Declare the actual source sample rate.
    /// </summary>
    public sealed partial class RawAudioFormatParam
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.RawAudioFormatTypeJsonConverter))]
        public global::tryAGI.OpenAI.RawAudioFormatType Type { get; set; }

        /// <summary>
        /// Source sample rate in Hz, as an integer from 8,000 through 48,000.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sample_rate")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int SampleRate { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RawAudioFormatParam" /> class.
        /// </summary>
        /// <param name="sampleRate">
        /// Source sample rate in Hz, as an integer from 8,000 through 48,000.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RawAudioFormatParam(
            int sampleRate,
            global::tryAGI.OpenAI.RawAudioFormatType type)
        {
            this.Type = type;
            this.SampleRate = sampleRate;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RawAudioFormatParam" /> class.
        /// </summary>
        public RawAudioFormatParam()
        {
        }

    }
}