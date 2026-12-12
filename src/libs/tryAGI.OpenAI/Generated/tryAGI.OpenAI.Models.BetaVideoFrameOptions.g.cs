
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Frame sampling, resizing, and crop options for a video read.
    /// </summary>
    public sealed partial class BetaVideoFrameOptions
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fps")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Fps { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size")]
        public global::tryAGI.OpenAI.BetaVideoDimensions? Size { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("crop")]
        public global::tryAGI.OpenAI.BetaVideoCrop? Crop { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoFrameOptions" /> class.
        /// </summary>
        /// <param name="fps"></param>
        /// <param name="size"></param>
        /// <param name="crop"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaVideoFrameOptions(
            double fps,
            global::tryAGI.OpenAI.BetaVideoDimensions? size,
            global::tryAGI.OpenAI.BetaVideoCrop? crop)
        {
            this.Fps = fps;
            this.Size = size;
            this.Crop = crop;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoFrameOptions" /> class.
        /// </summary>
        public BetaVideoFrameOptions()
        {
        }

    }
}