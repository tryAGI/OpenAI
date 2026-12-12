
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Properties of the source video.
    /// </summary>
    public sealed partial class BetaVideoMetadataParam
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("width")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long Width { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("height")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long Height { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double DurationSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_fps")]
        public double? SourceFps { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_audio")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasAudio { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoMetadataParam" /> class.
        /// </summary>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="durationSeconds"></param>
        /// <param name="hasAudio"></param>
        /// <param name="sourceFps"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaVideoMetadataParam(
            long width,
            long height,
            double durationSeconds,
            bool hasAudio,
            double? sourceFps)
        {
            this.Width = width;
            this.Height = height;
            this.DurationSeconds = durationSeconds;
            this.SourceFps = sourceFps;
            this.HasAudio = hasAudio;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoMetadataParam" /> class.
        /// </summary>
        public BetaVideoMetadataParam()
        {
        }

    }
}