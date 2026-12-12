
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The response from the image generation endpoint.
    /// </summary>
    public sealed partial class ImagesResponse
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
        /// The Unix timestamp (in seconds) of when the image was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Created { get; set; }

        /// <summary>
        /// The list of generated images.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.Image>? Data { get; set; }

        /// <summary>
        /// The background parameter used for the image generation. Either `transparent` or `opaque`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("background")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ImagesResponseBackgroundJsonConverter))]
        public global::tryAGI.OpenAI.ImagesResponseBackground? Background { get; set; }

        /// <summary>
        /// The output format of the generated or edited image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ImagesApiOutputFormatJsonConverter))]
        public global::tryAGI.OpenAI.ImagesApiOutputFormat? OutputFormat { get; set; }

        /// <summary>
        /// The image dimensions as a `WIDTHxHEIGHT` string, for example `1536x864`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.AnyOfJsonConverter<string, global::tryAGI.OpenAI.ImagesResponseSize?>))]
        public global::tryAGI.OpenAI.AnyOf<string, global::tryAGI.OpenAI.ImagesResponseSize?>? Size { get; set; }

        /// <summary>
        /// The quality of the image generated. One of `low`, `medium`, `high`, `xhigh`, or `max`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quality")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ImagesResponseQualityJsonConverter))]
        public global::tryAGI.OpenAI.ImagesResponseQuality? Quality { get; set; }

        /// <summary>
        /// Token usage information for image generation with GPT Image models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::tryAGI.OpenAI.ImageGenUsage? Usage { get; set; }

        /// <summary>
        /// Token usage for SVG authoring, separate from image rendering usage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("svg_usage")]
        public global::tryAGI.OpenAI.SvgUsage? SvgUsage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImagesResponse" /> class.
        /// </summary>
        /// <param name="created">
        /// The Unix timestamp (in seconds) of when the image was created.
        /// </param>
        /// <param name="model">
        /// The image model ID for this request. For some model names, the API returns a dated version. For example, requesting `gpt-image-2` returns `gpt-image-2-2026-04-21`. Otherwise, the API returns the requested model ID or the endpoint’s default model ID.
        /// </param>
        /// <param name="safetyIdentifier">
        /// The effective safety identifier used for safety monitoring and abuse detection. This is the non-empty `safety_identifier` from the request, or the deprecated `user` value when `safety_identifier` is omitted, null, or empty.
        /// </param>
        /// <param name="data">
        /// The list of generated images.
        /// </param>
        /// <param name="background">
        /// The background parameter used for the image generation. Either `transparent` or `opaque`.
        /// </param>
        /// <param name="outputFormat">
        /// The output format of the generated or edited image.
        /// </param>
        /// <param name="size">
        /// The image dimensions as a `WIDTHxHEIGHT` string, for example `1536x864`.
        /// </param>
        /// <param name="quality">
        /// The quality of the image generated. One of `low`, `medium`, `high`, `xhigh`, or `max`.
        /// </param>
        /// <param name="usage">
        /// Token usage information for image generation with GPT Image models.
        /// </param>
        /// <param name="svgUsage">
        /// Token usage for SVG authoring, separate from image rendering usage.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImagesResponse(
            int created,
            string? model,
            string? safetyIdentifier,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.Image>? data,
            global::tryAGI.OpenAI.ImagesResponseBackground? background,
            global::tryAGI.OpenAI.ImagesApiOutputFormat? outputFormat,
            global::tryAGI.OpenAI.AnyOf<string, global::tryAGI.OpenAI.ImagesResponseSize?>? size,
            global::tryAGI.OpenAI.ImagesResponseQuality? quality,
            global::tryAGI.OpenAI.ImageGenUsage? usage,
            global::tryAGI.OpenAI.SvgUsage? svgUsage)
        {
            this.Model = model;
            this.SafetyIdentifier = safetyIdentifier;
            this.Created = created;
            this.Data = data;
            this.Background = background;
            this.OutputFormat = outputFormat;
            this.Size = size;
            this.Quality = quality;
            this.Usage = usage;
            this.SvgUsage = svgUsage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImagesResponse" /> class.
        /// </summary>
        public ImagesResponse()
        {
        }

    }
}