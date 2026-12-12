
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Discard a live, unused audio buffer on this connection and lane.
    /// </summary>
    public sealed partial class BetaResponseContentPartBufferDeleteEvent
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaResponseContentPartBufferDeleteEventTypeJsonConverter))]
        public global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEventType Type { get; set; }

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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseContentPartBufferDeleteEvent" /> class.
        /// </summary>
        /// <param name="bufferId">
        /// The buffer identifier, scoped to this WebSocket connection and lane.
        /// </param>
        /// <param name="type"></param>
        /// <param name="streamId">
        /// The WebSocket lane. Omit this field to use the default lane.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResponseContentPartBufferDeleteEvent(
            string bufferId,
            global::tryAGI.OpenAI.BetaResponseContentPartBufferDeleteEventType type,
            string? streamId)
        {
            this.Type = type;
            this.BufferId = bufferId ?? throw new global::System.ArgumentNullException(nameof(bufferId));
            this.StreamId = streamId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseContentPartBufferDeleteEvent" /> class.
        /// </summary>
        public BetaResponseContentPartBufferDeleteEvent()
        {
        }

    }
}