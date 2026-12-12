
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Frame sampling, resizing, and crop options for a video read.
    /// </summary>
    public sealed partial class VideoFrameOptionsParam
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
        public global::tryAGI.OpenAI.VideoDimensionsParam? Size { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("crop")]
        public global::tryAGI.OpenAI.VideoCropParam? Crop { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoFrameOptionsParam" /> class.
        /// </summary>
        /// <param name="fps">
        /// The requested frame sampling rate in frames per second.
        /// </param>
        /// <param name="size"></param>
        /// <param name="crop"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoFrameOptionsParam(
            double fps,
            global::tryAGI.OpenAI.VideoDimensionsParam? size,
            global::tryAGI.OpenAI.VideoCropParam? crop)
        {
            this.Fps = fps;
            this.Size = size;
            this.Crop = crop;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoFrameOptionsParam" /> class.
        /// </summary>
        public VideoFrameOptionsParam()
        {
        }

    }
}