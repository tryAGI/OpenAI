
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Frame sampling, resizing, and crop options for a video read.
    /// </summary>
    public sealed partial class BetaVideoFrameOptionsParam
    {
        /// <summary>
        /// The requested frame sampling rate in frames per second.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fps")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Fps { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size")]
        public global::tryAGI.OpenAI.BetaVideoDimensionsParam? Size { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("crop")]
        public global::tryAGI.OpenAI.BetaVideoCropParam? Crop { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoFrameOptionsParam" /> class.
        /// </summary>
        /// <param name="fps">
        /// The requested frame sampling rate in frames per second.
        /// </param>
        /// <param name="size"></param>
        /// <param name="crop"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaVideoFrameOptionsParam(
            double fps,
            global::tryAGI.OpenAI.BetaVideoDimensionsParam? size,
            global::tryAGI.OpenAI.BetaVideoCropParam? crop)
        {
            this.Fps = fps;
            this.Size = size;
            this.Crop = crop;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoFrameOptionsParam" /> class.
        /// </summary>
        public BetaVideoFrameOptionsParam()
        {
        }

    }
}