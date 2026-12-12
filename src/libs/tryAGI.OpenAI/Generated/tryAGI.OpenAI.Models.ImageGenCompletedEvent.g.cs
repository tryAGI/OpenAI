
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Emitted when image generation has completed and the final image is available.
    /// </summary>
    public sealed partial class ImageGenCompletedEvent
    {
        /// <summary>
        /// The image model ID for this request. For some model names, the API returns a dated version. For example, requesting `gpt-image-2` returns `gpt-image-2-2026-04-21`. Otherwise, the API returns the requested model ID or the endpoint’s default model ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// The effective safety identifier used for safety monitoring and abuse detection. This is the non-empty `safety_identifier` from the request, or the deprecated `user` value when `safety_identifier` is omitted, null, or empty.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("safety_identifier")]
        public string? SafetyIdentifier { get; set; }

        /// <summary>
        /// The type of the event. Always `image_generation.completed`.
        /// </summary>
        /// <default>"image_generation.completed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "image_generation.completed";

        /// <summary>
        /// Base64-encoded image data, suitable for rendering as an image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("b64_json")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string B64Json { get; set; }

        /// <summary>
        /// The Unix timestamp when the event was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CreatedAt { get; set; }

        /// <summary>
        /// The image dimensions as a `WIDTHxHEIGHT` string, for example `1536x864`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.AnyOfJsonConverter<string, global::tryAGI.OpenAI.ImageGenCompletedEventSize?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.AnyOf<string, global::tryAGI.OpenAI.ImageGenCompletedEventSize?> Size { get; set; }

        /// <summary>
        /// The quality setting for the generated image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quality")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ImageGenCompletedEventQualityJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ImageGenCompletedEventQuality Quality { get; set; }

        /// <summary>
        /// The background setting for the generated image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("background")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ImageGenCompletedEventBackgroundJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ImageGenCompletedEventBackground Background { get; set; }

        /// <summary>
        /// The output format for the generated image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ImageGenCompletedEventOutputFormatJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ImageGenCompletedEventOutputFormat OutputFormat { get; set; }

        /// <summary>
        /// For the GPT image models only, the token usage information for the image generation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ImagesUsage Usage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageGenCompletedEvent" /> class.
        /// </summary>
        /// <param name="b64Json">
        /// Base64-encoded image data, suitable for rendering as an image.
        /// </param>
        /// <param name="createdAt">
        /// The Unix timestamp when the event was created.
        /// </param>
        /// <param name="size">
        /// The image dimensions as a `WIDTHxHEIGHT` string, for example `1536x864`.
        /// </param>
        /// <param name="quality">
        /// The quality setting for the generated image.
        /// </param>
        /// <param name="background">
        /// The background setting for the generated image.
        /// </param>
        /// <param name="outputFormat">
        /// The output format for the generated image.
        /// </param>
        /// <param name="usage">
        /// For the GPT image models only, the token usage information for the image generation.
        /// </param>
        /// <param name="model">
        /// The image model ID for this request. For some model names, the API returns a dated version. For example, requesting `gpt-image-2` returns `gpt-image-2-2026-04-21`. Otherwise, the API returns the requested model ID or the endpoint’s default model ID.
        /// </param>
        /// <param name="safetyIdentifier">
        /// The effective safety identifier used for safety monitoring and abuse detection. This is the non-empty `safety_identifier` from the request, or the deprecated `user` value when `safety_identifier` is omitted, null, or empty.
        /// </param>
        /// <param name="type">
        /// The type of the event. Always `image_generation.completed`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImageGenCompletedEvent(
            string b64Json,
            int createdAt,
            global::tryAGI.OpenAI.AnyOf<string, global::tryAGI.OpenAI.ImageGenCompletedEventSize?> size,
            global::tryAGI.OpenAI.ImageGenCompletedEventQuality quality,
            global::tryAGI.OpenAI.ImageGenCompletedEventBackground background,
            global::tryAGI.OpenAI.ImageGenCompletedEventOutputFormat outputFormat,
            global::tryAGI.OpenAI.ImagesUsage usage,
            string? model,
            string? safetyIdentifier,
            string type = "image_generation.completed")
        {
            this.Model = model;
            this.SafetyIdentifier = safetyIdentifier;
            this.Type = type;
            this.B64Json = b64Json ?? throw new global::System.ArgumentNullException(nameof(b64Json));
            this.CreatedAt = createdAt;
            this.Size = size;
            this.Quality = quality;
            this.Background = background;
            this.OutputFormat = outputFormat;
            this.Usage = usage ?? throw new global::System.ArgumentNullException(nameof(usage));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageGenCompletedEvent" /> class.
        /// </summary>
        public ImageGenCompletedEvent()
        {
        }

    }
}