
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaWebSearchImageResult
    {
        /// <summary>
        /// The result type. Always `image_result`.<br/>
        /// Default Value: image_result
        /// </summary>
        /// <default>"image_result"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "image_result";

        /// <summary>
        /// The canonical image URL for the result.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ImageUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thumbnail_url")]
        public string? ThumbnailUrl { get; set; }

        /// <summary>
        /// The source website that published the image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_website_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SourceWebsiteUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("caption")]
        public string? Caption { get; set; }

        /// <summary>
        /// Indexed original image width in pixels, when available. May differ from the current asset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_width")]
        public int? ImageWidth { get; set; }

        /// <summary>
        /// Indexed original image height in pixels, when available. May differ from the current asset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_height")]
        public int? ImageHeight { get; set; }

        /// <summary>
        /// Indexed thumbnail width in pixels, when available. May differ from the current asset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thumbnail_width")]
        public int? ThumbnailWidth { get; set; }

        /// <summary>
        /// Indexed thumbnail height in pixels, when available. May differ from the current asset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thumbnail_height")]
        public int? ThumbnailHeight { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWebSearchImageResult" /> class.
        /// </summary>
        /// <param name="imageUrl">
        /// The canonical image URL for the result.
        /// </param>
        /// <param name="sourceWebsiteUrl">
        /// The source website that published the image.
        /// </param>
        /// <param name="thumbnailUrl"></param>
        /// <param name="caption"></param>
        /// <param name="imageWidth">
        /// Indexed original image width in pixels, when available. May differ from the current asset.
        /// </param>
        /// <param name="imageHeight">
        /// Indexed original image height in pixels, when available. May differ from the current asset.
        /// </param>
        /// <param name="thumbnailWidth">
        /// Indexed thumbnail width in pixels, when available. May differ from the current asset.
        /// </param>
        /// <param name="thumbnailHeight">
        /// Indexed thumbnail height in pixels, when available. May differ from the current asset.
        /// </param>
        /// <param name="type">
        /// The result type. Always `image_result`.<br/>
        /// Default Value: image_result
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaWebSearchImageResult(
            string imageUrl,
            string sourceWebsiteUrl,
            string? thumbnailUrl,
            string? caption,
            int? imageWidth,
            int? imageHeight,
            int? thumbnailWidth,
            int? thumbnailHeight,
            string type = "image_result")
        {
            this.Type = type;
            this.ImageUrl = imageUrl ?? throw new global::System.ArgumentNullException(nameof(imageUrl));
            this.ThumbnailUrl = thumbnailUrl;
            this.SourceWebsiteUrl = sourceWebsiteUrl ?? throw new global::System.ArgumentNullException(nameof(sourceWebsiteUrl));
            this.Caption = caption;
            this.ImageWidth = imageWidth;
            this.ImageHeight = imageHeight;
            this.ThumbnailWidth = thumbnailWidth;
            this.ThumbnailHeight = thumbnailHeight;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWebSearchImageResult" /> class.
        /// </summary>
        public BetaWebSearchImageResult()
        {
        }

    }
}