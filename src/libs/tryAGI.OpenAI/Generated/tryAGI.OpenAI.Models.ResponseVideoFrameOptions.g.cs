
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponseVideoFrameOptions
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
        [global::System.Text.Json.Serialization.JsonPropertyName("crop")]
        public global::tryAGI.OpenAI.ResponseVideoFrameOptionsCrop? Crop { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size")]
        public global::tryAGI.OpenAI.ResponseVideoFrameOptionsSize? Size { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseVideoFrameOptions" /> class.
        /// </summary>
        /// <param name="fps"></param>
        /// <param name="crop"></param>
        /// <param name="size"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponseVideoFrameOptions(
            double fps,
            global::tryAGI.OpenAI.ResponseVideoFrameOptionsCrop? crop,
            global::tryAGI.OpenAI.ResponseVideoFrameOptionsSize? size)
        {
            this.Fps = fps;
            this.Crop = crop;
            this.Size = size;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseVideoFrameOptions" /> class.
        /// </summary>
        public ResponseVideoFrameOptions()
        {
        }

    }
}