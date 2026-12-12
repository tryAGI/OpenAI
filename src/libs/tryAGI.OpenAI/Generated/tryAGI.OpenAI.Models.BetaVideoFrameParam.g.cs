
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaVideoFrameParam
    {
        /// <summary>
        /// The decoded frame's timestamp in source seconds. It must fall in the requested interval, inclusive of the start and exclusive of the end, with the end capped at the source duration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamp_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double TimestampSeconds { get; set; }

        /// <summary>
        /// A PNG or JPEG frame as an inline base64 data URL. Each image may be up to 50 MiB before base64 encoding.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ImageUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoFrameParam" /> class.
        /// </summary>
        /// <param name="timestampSeconds">
        /// The decoded frame's timestamp in source seconds. It must fall in the requested interval, inclusive of the start and exclusive of the end, with the end capped at the source duration.
        /// </param>
        /// <param name="imageUrl">
        /// A PNG or JPEG frame as an inline base64 data URL. Each image may be up to 50 MiB before base64 encoding.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaVideoFrameParam(
            double timestampSeconds,
            string imageUrl)
        {
            this.TimestampSeconds = timestampSeconds;
            this.ImageUrl = imageUrl ?? throw new global::System.ArgumentNullException(nameof(imageUrl));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoFrameParam" /> class.
        /// </summary>
        public BetaVideoFrameParam()
        {
        }

    }
}