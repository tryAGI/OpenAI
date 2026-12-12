
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Optional context for a content buffer error.
    /// </summary>
    public sealed partial class BetaResponseWsErrorErrorDetails
    {
        /// <summary>
        /// The affected buffer, when known.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buffer_id")]
        public string? BufferId { get; set; }

        /// <summary>
        /// Unix expiration timestamp, present only if the buffer remains live.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        public int? ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseWsErrorErrorDetails" /> class.
        /// </summary>
        /// <param name="bufferId">
        /// The affected buffer, when known.
        /// </param>
        /// <param name="expiresAt">
        /// Unix expiration timestamp, present only if the buffer remains live.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResponseWsErrorErrorDetails(
            string? bufferId,
            int? expiresAt)
        {
            this.BufferId = bufferId;
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseWsErrorErrorDetails" /> class.
        /// </summary>
        public BetaResponseWsErrorErrorDetails()
        {
        }

    }
}