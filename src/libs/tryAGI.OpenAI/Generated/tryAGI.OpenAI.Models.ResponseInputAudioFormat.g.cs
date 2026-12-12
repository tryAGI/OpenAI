
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Source format. sample_rate is required only for raw PCM.
    /// </summary>
    public sealed partial class ResponseInputAudioFormat
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseInputAudioFormatTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ResponseInputAudioFormatType Type { get; set; }

        /// <summary>
        /// Source sample rate in Hz for raw PCM only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sample_rate")]
        public int? SampleRate { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseInputAudioFormat" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="sampleRate">
        /// Source sample rate in Hz for raw PCM only.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponseInputAudioFormat(
            global::tryAGI.OpenAI.ResponseInputAudioFormatType type,
            int? sampleRate)
        {
            this.Type = type;
            this.SampleRate = sampleRate;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseInputAudioFormat" /> class.
        /// </summary>
        public ResponseInputAudioFormat()
        {
        }

    }
}