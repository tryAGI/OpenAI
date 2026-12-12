
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Create a temporary audio buffer on this connection and lane. Declare the actual<br/>
    /// source format and wait for `content_part_buffer.created` before appending.<br/>
    /// The buffer expires five minutes after creation or the last successful append.<br/>
    /// At most 16 buffers may be live on one connection. Live buffers and accepted<br/>
    /// in-flight buffered responses share a 64 MiB audio budget. Closing the connection<br/>
    /// discards its buffers. Each control event must fit within 512 KiB of JSON.
    /// </summary>
    public sealed partial class BetaResponseContentPartBufferCreateEvent
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaResponseContentPartBufferCreateEventTypeJsonConverter))]
        public global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEventType Type { get; set; }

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
        /// Declares the format of the audio that will be appended to a buffer. Encoded<br/>
        /// chunks must concatenate into a single valid file; raw chunks must concatenate<br/>
        /// into valid samples in the declared format.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.BetaContentPartBufferAudio Content { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseContentPartBufferCreateEvent" /> class.
        /// </summary>
        /// <param name="bufferId">
        /// The buffer identifier, scoped to this WebSocket connection and lane.
        /// </param>
        /// <param name="content">
        /// Declares the format of the audio that will be appended to a buffer. Encoded<br/>
        /// chunks must concatenate into a single valid file; raw chunks must concatenate<br/>
        /// into valid samples in the declared format.
        /// </param>
        /// <param name="type"></param>
        /// <param name="streamId">
        /// The WebSocket lane. Omit this field to use the default lane.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResponseContentPartBufferCreateEvent(
            string bufferId,
            global::tryAGI.OpenAI.BetaContentPartBufferAudio content,
            global::tryAGI.OpenAI.BetaResponseContentPartBufferCreateEventType type,
            string? streamId)
        {
            this.Type = type;
            this.BufferId = bufferId ?? throw new global::System.ArgumentNullException(nameof(bufferId));
            this.StreamId = streamId;
            this.Content = content ?? throw new global::System.ArgumentNullException(nameof(content));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseContentPartBufferCreateEvent" /> class.
        /// </summary>
        public BetaResponseContentPartBufferCreateEvent()
        {
        }

    }
}