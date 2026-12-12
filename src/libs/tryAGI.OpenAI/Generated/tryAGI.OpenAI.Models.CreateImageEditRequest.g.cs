
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateImageEditRequest
    {
        /// <summary>
        /// Number of frames for GIF output. Accepts integers from 2 through 16. Defaults to 9 when omitted. Only supported with output_format=gif. The requested size must satisfy the selected model's GIF size limits. GIF output does not support streaming, partial images, masks, or custom output compression. Requires access to the GIF preview for the selected model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frame_count")]
        public int? FrameCount { get; set; }

        /// <summary>
        /// Requested delay per GIF frame, in milliseconds. Defaults to 200 when omitted. GIF output rounds to the nearest 10 ms and caps the encoded delay at 655,350 ms per frame. Only supported with output_format=gif.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frame_duration_ms")]
        public int? FrameDurationMs { get; set; }

        /// <summary>
        /// Computation spent planning the image, independently of rendering quality. Uses the image model's configured default when omitted. For SVG output, controls the reference image, independently of the SVG author's reasoning.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("complexity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ComplexityJsonConverter))]
        public global::tryAGI.OpenAI.Complexity? Complexity { get; set; }

        /// <summary>
        /// The image(s) to edit. Must be a supported image file or an array of images.<br/>
        /// For the GPT image models (`gpt-image-1-mini`, `gpt-image-1.5`,<br/>
        /// `gpt-image-2`, `gpt-image-2-2026-04-21`, `gpt-image-2.5-sunburst`,<br/>
        /// `gpt-image-2.5-sunburst-2026-09-08`, `gpt-image-2.5-flare`, and<br/>
        /// `gpt-image-2.5-flare-2026-09-08`), each image should be a `png`, `webp`, or `jpg`<br/>
        /// file less than 50MB. You can provide up to 16 images. `chatgpt-image-latest`<br/>
        /// follows the same input constraints as GPT image models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.AnyOfJsonConverter<byte[], global::System.Collections.Generic.IList<byte[]>>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.AnyOf<byte[], global::System.Collections.Generic.IList<byte[]>> Image { get; set; }

        /// <summary>
        /// A text description of the desired image(s). The maximum length is 32000 characters for the GPT image models.<br/>
        /// Example: A cute baby sea otter wearing a beret
        /// </summary>
        /// <example>A cute baby sea otter wearing a beret</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Prompt { get; set; }

        /// <summary>
        /// An additional image whose fully transparent areas (e.g. where alpha is zero) indicate where `image` should be edited. If there are multiple images provided, the mask will be applied on the first image. Must be a valid PNG file, less than 4MB, and have the same dimensions as `image`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mask")]
        public byte[]? Mask { get; set; }

        /// <summary>
        /// An additional image whose fully transparent areas (e.g. where alpha is zero) indicate where `image` should be edited. If there are multiple images provided, the mask will be applied on the first image. Must be a valid PNG file, less than 4MB, and have the same dimensions as `image`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maskname")]
        public string? Maskname { get; set; }

        /// <summary>
        /// A transparent PNG overlaid on the first image to guide the edit. Must match that image's dimensions after orientation and contain transparent pixels. Supports GPT Image 2.5. Cannot be combined with mask.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("markup")]
        public byte[]? Markup { get; set; }

        /// <summary>
        /// A transparent PNG overlaid on the first image to guide the edit. Must match that image's dimensions after orientation and contain transparent pixels. Supports GPT Image 2.5. Cannot be combined with mask.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("markupname")]
        public string? Markupname { get; set; }

        /// <summary>
        /// Controls content filtering for GPT Image edits. Use `auto` for standard filtering or `low` for less restrictive filtering.<br/>
        /// Default Value: auto
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("moderation")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ImageModerationJsonConverter))]
        public global::tryAGI.OpenAI.ImageModeration? Moderation { get; set; }

        /// <summary>
        /// Set the background of the generated image(s). This parameter is only supported for<br/>
        /// the GPT image models. Must be one of `transparent`, `opaque`, or `auto` (default<br/>
        /// value). When `auto` is used, the model will automatically determine the best<br/>
        /// background for the image.<br/>
        /// `gpt-image-2.5-sunburst` and `gpt-image-2.5-flare`, including their `2026-09-08`<br/>
        /// snapshots, support `opaque` and `transparent` backgrounds. Transparent backgrounds<br/>
        /// are available for supported GPT Image models. For `gpt-image-2` and<br/>
        /// `gpt-image-2-2026-04-21`, this support is in preview. When using `transparent`,<br/>
        /// set the output format to `png` or `webp`.<br/>
        /// Default Value: auto<br/>
        /// Example: transparent
        /// </summary>
        /// <example>transparent</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("background")]
        public global::tryAGI.OpenAI.CreateImageEditRequestBackground? Background { get; set; }

        /// <summary>
        /// The GPT image model to use for image editing<br/>
        /// (`gpt-image-1-mini`, `gpt-image-1.5`, `gpt-image-2`,<br/>
        /// `gpt-image-2-2026-04-21`, `gpt-image-2.5-sunburst`,<br/>
        /// `gpt-image-2.5-sunburst-2026-09-08`, `gpt-image-2.5-flare`,<br/>
        /// `gpt-image-2.5-flare-2026-09-08`, `gpt-image-2.6-sunburst`, `gpt-image-2.6-flare`,<br/>
        /// or `chatgpt-image-latest`).<br/>
        /// `gpt-image-1` was shut down on October 23, 2026. Use<br/>
        /// `gpt-image-2.5-sunburst` or `gpt-image-2.5-flare` instead.<br/>
        /// Example: gpt-image-2.6-flare
        /// </summary>
        /// <example>gpt-image-2.6-flare</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.AnyOfJsonConverter<string, global::tryAGI.OpenAI.CreateImageEditRequestModel?>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.AnyOf<string, global::tryAGI.OpenAI.CreateImageEditRequestModel?> Model { get; set; }

        /// <summary>
        /// The number of images to generate. Must be between 1 and 10.<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("n")]
        public int? N { get; set; }

        /// <summary>
        /// The size of the generated images. Defaults to `auto`. For `gpt-image-2`, `gpt-image-2-2026-04-21`, `gpt-image-2.5-sunburst`, `gpt-image-2.5-sunburst-2026-09-08`, `gpt-image-2.5-flare`, and `gpt-image-2.5-flare-2026-09-08`, arbitrary resolutions are supported as `WIDTHxHEIGHT` strings, for example `1536x864`. Width and height must both be divisible by 16 and the requested aspect ratio must be between 1:3 and 3:1. Resolutions above `2560x1440` are experimental, and the maximum supported resolution is `3840x2160`. The requested size must also satisfy the model's current pixel and edge limits. The standard sizes `1024x1024`, `1536x1024`, and `1024x1536` are supported by the GPT image models; `auto` is supported for models that allow automatic sizing.<br/>
        /// Default Value: auto<br/>
        /// Example: 1024x1024
        /// </summary>
        /// <example>1024x1024</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("size")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.AnyOfJsonConverter<string, global::tryAGI.OpenAI.CreateImageEditRequestSize?>))]
        public global::tryAGI.OpenAI.AnyOf<string, global::tryAGI.OpenAI.CreateImageEditRequestSize?>? Size { get; set; }

        /// <summary>
        /// Legacy response format parameter for retired image models. Unsupported for GPT image models, which always return base64-encoded images.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.CreateImageEditRequestResponseFormatJsonConverter))]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::tryAGI.OpenAI.CreateImageEditRequestResponseFormat? ResponseFormat { get; set; }

        /// <summary>
        /// The format in which the generated images are returned. This parameter is<br/>
        /// only supported for the GPT image models.<br/>
        /// The default value is `png`.<br/>
        /// SVG output requires a supported image model and project access.<br/>
        /// Default Value: png<br/>
        /// Example: png
        /// </summary>
        /// <example>png</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_format")]
        public global::tryAGI.OpenAI.ImagesApiOutputFormat? OutputFormat { get; set; }

        /// <summary>
        /// Selects the author model and reasoning effort for `output_format=svg`. Supply `svg.model` when SVG model selection is enabled. Otherwise, omit this object. SVG output requires `n=1` and cannot use streaming, partial images, or output compression. Use multipart fields such as `svg[model]`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("svg")]
        public global::tryAGI.OpenAI.SvgParam? Svg { get; set; }

        /// <summary>
        /// The compression level (0-100%) for the generated images. This parameter<br/>
        /// is only supported for the GPT image models with the `webp` or `jpeg` output<br/>
        /// formats, and defaults to 100.<br/>
        /// Default Value: 100<br/>
        /// Example: 100
        /// </summary>
        /// <example>100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_compression")]
        public int? OutputCompression { get; set; }

        /// <summary>
        /// A stable identifier for an end user in your organization, used for safety monitoring and abuse detection. Hash a username or email address to avoid sending identifying information. A non-empty value takes precedence over the deprecated `user` parameter. If omitted, null, or empty, the API uses `user` when available. [Learn more](https://developers.openai.com/api/docs/guides/safety-best-practices#implement-safety-identifiers).<br/>
        /// Example: user-1234
        /// </summary>
        /// <example>user-1234</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("safety_identifier")]
        public string? SafetyIdentifier { get; set; }

        /// <summary>
        /// Deprecated: use `safety_identifier` instead. This parameter remains accepted for backward compatibility and is used when `safety_identifier` is omitted, null, or empty. [Learn more](https://developers.openai.com/api/docs/guides/safety-best-practices#implement-safety-identifiers).<br/>
        /// Example: user-1234
        /// </summary>
        /// <example>user-1234</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("user")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public string? User { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_fidelity")]
        public global::tryAGI.OpenAI.InputFidelity? InputFidelity { get; set; }

        /// <summary>
        /// Edit the image in streaming mode. Defaults to `false`. See the<br/>
        /// [Image generation guide](https://developers.openai.com/api/docs/guides/image-generation) for more information.<br/>
        /// Default Value: false<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("stream")]
        public bool? Stream { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("partial_images")]
        public int? PartialImages { get; set; }

        /// <summary>
        /// The quality of the image that will be generated for GPT image models. The GPT image models support `low`, `medium`, and `high`. `gpt-image-2.5-sunburst` and `gpt-image-2.5-flare`, including their `2026-09-08` snapshots, also support `xhigh` and `max`. Defaults to `auto`.<br/>
        /// Default Value: auto<br/>
        /// Example: high
        /// </summary>
        /// <example>high</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("quality")]
        public global::tryAGI.OpenAI.CreateImageEditRequestQuality? Quality { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateImageEditRequest" /> class.
        /// </summary>
        /// <param name="image">
        /// The image(s) to edit. Must be a supported image file or an array of images.<br/>
        /// For the GPT image models (`gpt-image-1-mini`, `gpt-image-1.5`,<br/>
        /// `gpt-image-2`, `gpt-image-2-2026-04-21`, `gpt-image-2.5-sunburst`,<br/>
        /// `gpt-image-2.5-sunburst-2026-09-08`, `gpt-image-2.5-flare`, and<br/>
        /// `gpt-image-2.5-flare-2026-09-08`), each image should be a `png`, `webp`, or `jpg`<br/>
        /// file less than 50MB. You can provide up to 16 images. `chatgpt-image-latest`<br/>
        /// follows the same input constraints as GPT image models.
        /// </param>
        /// <param name="prompt">
        /// A text description of the desired image(s). The maximum length is 32000 characters for the GPT image models.<br/>
        /// Example: A cute baby sea otter wearing a beret
        /// </param>
        /// <param name="model">
        /// The GPT image model to use for image editing<br/>
        /// (`gpt-image-1-mini`, `gpt-image-1.5`, `gpt-image-2`,<br/>
        /// `gpt-image-2-2026-04-21`, `gpt-image-2.5-sunburst`,<br/>
        /// `gpt-image-2.5-sunburst-2026-09-08`, `gpt-image-2.5-flare`,<br/>
        /// `gpt-image-2.5-flare-2026-09-08`, `gpt-image-2.6-sunburst`, `gpt-image-2.6-flare`,<br/>
        /// or `chatgpt-image-latest`).<br/>
        /// `gpt-image-1` was shut down on October 23, 2026. Use<br/>
        /// `gpt-image-2.5-sunburst` or `gpt-image-2.5-flare` instead.<br/>
        /// Example: gpt-image-2.6-flare
        /// </param>
        /// <param name="frameCount">
        /// Number of frames for GIF output. Accepts integers from 2 through 16. Defaults to 9 when omitted. Only supported with output_format=gif. The requested size must satisfy the selected model's GIF size limits. GIF output does not support streaming, partial images, masks, or custom output compression. Requires access to the GIF preview for the selected model.
        /// </param>
        /// <param name="frameDurationMs">
        /// Requested delay per GIF frame, in milliseconds. Defaults to 200 when omitted. GIF output rounds to the nearest 10 ms and caps the encoded delay at 655,350 ms per frame. Only supported with output_format=gif.
        /// </param>
        /// <param name="complexity">
        /// Computation spent planning the image, independently of rendering quality. Uses the image model's configured default when omitted. For SVG output, controls the reference image, independently of the SVG author's reasoning.
        /// </param>
        /// <param name="mask">
        /// An additional image whose fully transparent areas (e.g. where alpha is zero) indicate where `image` should be edited. If there are multiple images provided, the mask will be applied on the first image. Must be a valid PNG file, less than 4MB, and have the same dimensions as `image`.
        /// </param>
        /// <param name="maskname">
        /// An additional image whose fully transparent areas (e.g. where alpha is zero) indicate where `image` should be edited. If there are multiple images provided, the mask will be applied on the first image. Must be a valid PNG file, less than 4MB, and have the same dimensions as `image`.
        /// </param>
        /// <param name="markup">
        /// A transparent PNG overlaid on the first image to guide the edit. Must match that image's dimensions after orientation and contain transparent pixels. Supports GPT Image 2.5. Cannot be combined with mask.
        /// </param>
        /// <param name="markupname">
        /// A transparent PNG overlaid on the first image to guide the edit. Must match that image's dimensions after orientation and contain transparent pixels. Supports GPT Image 2.5. Cannot be combined with mask.
        /// </param>
        /// <param name="moderation">
        /// Controls content filtering for GPT Image edits. Use `auto` for standard filtering or `low` for less restrictive filtering.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="background">
        /// Set the background of the generated image(s). This parameter is only supported for<br/>
        /// the GPT image models. Must be one of `transparent`, `opaque`, or `auto` (default<br/>
        /// value). When `auto` is used, the model will automatically determine the best<br/>
        /// background for the image.<br/>
        /// `gpt-image-2.5-sunburst` and `gpt-image-2.5-flare`, including their `2026-09-08`<br/>
        /// snapshots, support `opaque` and `transparent` backgrounds. Transparent backgrounds<br/>
        /// are available for supported GPT Image models. For `gpt-image-2` and<br/>
        /// `gpt-image-2-2026-04-21`, this support is in preview. When using `transparent`,<br/>
        /// set the output format to `png` or `webp`.<br/>
        /// Default Value: auto<br/>
        /// Example: transparent
        /// </param>
        /// <param name="n">
        /// The number of images to generate. Must be between 1 and 10.<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="size">
        /// The size of the generated images. Defaults to `auto`. For `gpt-image-2`, `gpt-image-2-2026-04-21`, `gpt-image-2.5-sunburst`, `gpt-image-2.5-sunburst-2026-09-08`, `gpt-image-2.5-flare`, and `gpt-image-2.5-flare-2026-09-08`, arbitrary resolutions are supported as `WIDTHxHEIGHT` strings, for example `1536x864`. Width and height must both be divisible by 16 and the requested aspect ratio must be between 1:3 and 3:1. Resolutions above `2560x1440` are experimental, and the maximum supported resolution is `3840x2160`. The requested size must also satisfy the model's current pixel and edge limits. The standard sizes `1024x1024`, `1536x1024`, and `1024x1536` are supported by the GPT image models; `auto` is supported for models that allow automatic sizing.<br/>
        /// Default Value: auto<br/>
        /// Example: 1024x1024
        /// </param>
        /// <param name="outputFormat">
        /// The format in which the generated images are returned. This parameter is<br/>
        /// only supported for the GPT image models.<br/>
        /// The default value is `png`.<br/>
        /// SVG output requires a supported image model and project access.<br/>
        /// Default Value: png<br/>
        /// Example: png
        /// </param>
        /// <param name="svg">
        /// Selects the author model and reasoning effort for `output_format=svg`. Supply `svg.model` when SVG model selection is enabled. Otherwise, omit this object. SVG output requires `n=1` and cannot use streaming, partial images, or output compression. Use multipart fields such as `svg[model]`.
        /// </param>
        /// <param name="outputCompression">
        /// The compression level (0-100%) for the generated images. This parameter<br/>
        /// is only supported for the GPT image models with the `webp` or `jpeg` output<br/>
        /// formats, and defaults to 100.<br/>
        /// Default Value: 100<br/>
        /// Example: 100
        /// </param>
        /// <param name="safetyIdentifier">
        /// A stable identifier for an end user in your organization, used for safety monitoring and abuse detection. Hash a username or email address to avoid sending identifying information. A non-empty value takes precedence over the deprecated `user` parameter. If omitted, null, or empty, the API uses `user` when available. [Learn more](https://developers.openai.com/api/docs/guides/safety-best-practices#implement-safety-identifiers).<br/>
        /// Example: user-1234
        /// </param>
        /// <param name="inputFidelity"></param>
        /// <param name="stream">
        /// Edit the image in streaming mode. Defaults to `false`. See the<br/>
        /// [Image generation guide](https://developers.openai.com/api/docs/guides/image-generation) for more information.<br/>
        /// Default Value: false<br/>
        /// Example: false
        /// </param>
        /// <param name="partialImages"></param>
        /// <param name="quality">
        /// The quality of the image that will be generated for GPT image models. The GPT image models support `low`, `medium`, and `high`. `gpt-image-2.5-sunburst` and `gpt-image-2.5-flare`, including their `2026-09-08` snapshots, also support `xhigh` and `max`. Defaults to `auto`.<br/>
        /// Default Value: auto<br/>
        /// Example: high
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateImageEditRequest(
            global::tryAGI.OpenAI.AnyOf<byte[], global::System.Collections.Generic.IList<byte[]>> image,
            string prompt,
            global::tryAGI.OpenAI.AnyOf<string, global::tryAGI.OpenAI.CreateImageEditRequestModel?> model,
            int? frameCount,
            int? frameDurationMs,
            global::tryAGI.OpenAI.Complexity? complexity,
            byte[]? mask,
            string? maskname,
            byte[]? markup,
            string? markupname,
            global::tryAGI.OpenAI.ImageModeration? moderation,
            global::tryAGI.OpenAI.CreateImageEditRequestBackground? background,
            int? n,
            global::tryAGI.OpenAI.AnyOf<string, global::tryAGI.OpenAI.CreateImageEditRequestSize?>? size,
            global::tryAGI.OpenAI.ImagesApiOutputFormat? outputFormat,
            global::tryAGI.OpenAI.SvgParam? svg,
            int? outputCompression,
            string? safetyIdentifier,
            global::tryAGI.OpenAI.InputFidelity? inputFidelity,
            bool? stream,
            int? partialImages,
            global::tryAGI.OpenAI.CreateImageEditRequestQuality? quality)
        {
            this.FrameCount = frameCount;
            this.FrameDurationMs = frameDurationMs;
            this.Complexity = complexity;
            this.Image = image;
            this.Prompt = prompt ?? throw new global::System.ArgumentNullException(nameof(prompt));
            this.Mask = mask;
            this.Maskname = maskname;
            this.Markup = markup;
            this.Markupname = markupname;
            this.Moderation = moderation;
            this.Background = background;
            this.Model = model;
            this.N = n;
            this.Size = size;
            this.OutputFormat = outputFormat;
            this.Svg = svg;
            this.OutputCompression = outputCompression;
            this.SafetyIdentifier = safetyIdentifier;
            this.InputFidelity = inputFidelity;
            this.Stream = stream;
            this.PartialImages = partialImages;
            this.Quality = quality;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateImageEditRequest" /> class.
        /// </summary>
        public CreateImageEditRequest()
        {
        }

    }
}