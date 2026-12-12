
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Append successive chunks of one recording in order. Encode each chunk<br/>
    /// independently as standard base64, without a data URL prefix, and wait for<br/>
    /// `content_part_buffer.appended` before appending again or creating a response.<br/>
    /// Each append is limited to 256 KiB of decoded audio and 512 KiB of control-event<br/>
    /// JSON. The complete clip must be at most 20 minutes and fit within the 50 MiB<br/>
    /// data URL limit after base64 encoding, including its prefix. Do not replay an<br/>
    /// append after an error or connection loss when acceptance is uncertain.
    /// </summary>
    public sealed partial class BetaResponseContentPartBufferAppendEvent
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaResponseContentPartBufferAppendEventTypeJsonConverter))]
        public global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEventType Type { get; set; }

        /// <summary>
        /// The buffer identifier, scoped to this WebSocket connection and lane.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buffer_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BufferId { get; set; }

        /// <summary>
        /// The WebSocket lane. Omit this field to use the default lane.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream_id")]
        public string? StreamId { get; set; }

        /// <summary>
        /// Independently encoded standard base64 audio bytes, without a data URL prefix.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseContentPartBufferAppendEvent" /> class.
        /// </summary>
        /// <param name="bufferId">
        /// The buffer identifier, scoped to this WebSocket connection and lane.
        /// </param>
        /// <param name="data">
        /// Independently encoded standard base64 audio bytes, without a data URL prefix.
        /// </param>
        /// <param name="type"></param>
        /// <param name="streamId">
        /// The WebSocket lane. Omit this field to use the default lane.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResponseContentPartBufferAppendEvent(
            string bufferId,
            byte[] data,
            global::tryAGI.OpenAI.BetaResponseContentPartBufferAppendEventType type,
            string? streamId)
        {
            this.Type = type;
            this.BufferId = bufferId ?? throw new global::System.ArgumentNullException(nameof(bufferId));
            this.StreamId = streamId;
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseContentPartBufferAppendEvent" /> class.
        /// </summary>
        public BetaResponseContentPartBufferAppendEvent()
        {
        }

    }
}