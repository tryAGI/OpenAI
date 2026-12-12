
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A reference to one temporary content buffer on this WebSocket connection and<br/>
    /// lane. Only valid inside user-message content in `response.create`. Acceptance<br/>
    /// consumes the buffer once. A connection accepts at most 16 in-flight buffered<br/>
    /// responses. The reference contains exactly `type` and `buffer_id`; it is not a<br/>
    /// stored item or output content.
    /// </summary>
    public sealed partial class ContentPartBufferReference
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ContentPartBufferReferenceTypeJsonConverter))]
        public global::tryAGI.OpenAI.ContentPartBufferReferenceType Type { get; set; }

        /// <summary>
        /// The identifier supplied when creating the buffer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buffer_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BufferId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentPartBufferReference" /> class.
        /// </summary>
        /// <param name="bufferId">
        /// The identifier supplied when creating the buffer.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ContentPartBufferReference(
            string bufferId,
            global::tryAGI.OpenAI.ContentPartBufferReferenceType type)
        {
            this.Type = type;
            this.BufferId = bufferId ?? throw new global::System.ArgumentNullException(nameof(bufferId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentPartBufferReference" /> class.
        /// </summary>
        public ContentPartBufferReference()
        {
        }

    }
}