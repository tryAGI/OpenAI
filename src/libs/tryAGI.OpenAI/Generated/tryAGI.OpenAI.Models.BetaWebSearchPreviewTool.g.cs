
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// This tool searches the web for relevant results to use in a response. Learn more about the [web search tool](https://developers.openai.com/api/docs/guides/tools-web-search).
    /// </summary>
    public sealed partial class BetaWebSearchPreviewTool
    {
        /// <summary>
        /// The type of the web search tool. One of `web_search_preview` or `web_search_preview_2025_03_11`.<br/>
        /// Default Value: web_search_preview
        /// </summary>
        /// <default>global::tryAGI.OpenAI.BetaWebSearchPreviewToolType.WebSearchPreview</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaWebSearchPreviewToolTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.BetaWebSearchPreviewToolType Type { get; set; } = global::tryAGI.OpenAI.BetaWebSearchPreviewToolType.WebSearchPreview;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_location")]
        public global::tryAGI.OpenAI.BetaApproximateLocation? UserLocation { get; set; }

        /// <summary>
        /// High level guidance for the amount of context window space to use for the search. One of `low`, `medium`, or `high`. `medium` is the default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("search_context_size")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaSearchContextSizeJsonConverter))]
        public global::tryAGI.OpenAI.BetaSearchContextSize? SearchContextSize { get; set; }

        /// <summary>
        /// Response only. Omit this field when using `web_search_preview` or `web_search_preview_2025_03_11`. To choose which content types to search, use `web_search`.<br/>
        /// Included only in responses
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("search_content_types")]
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaSearchContentType>? SearchContentTypes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWebSearchPreviewTool" /> class.
        /// </summary>
        /// <param name="type">
        /// The type of the web search tool. One of `web_search_preview` or `web_search_preview_2025_03_11`.<br/>
        /// Default Value: web_search_preview
        /// </param>
        /// <param name="userLocation"></param>
        /// <param name="searchContextSize">
        /// High level guidance for the amount of context window space to use for the search. One of `low`, `medium`, or `high`. `medium` is the default.
        /// </param>
        /// <param name="searchContentTypes">
        /// Response only. Omit this field when using `web_search_preview` or `web_search_preview_2025_03_11`. To choose which content types to search, use `web_search`.<br/>
        /// Included only in responses
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaWebSearchPreviewTool(
            global::tryAGI.OpenAI.BetaWebSearchPreviewToolType type,
            global::tryAGI.OpenAI.BetaApproximateLocation? userLocation,
            global::tryAGI.OpenAI.BetaSearchContextSize? searchContextSize,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaSearchContentType>? searchContentTypes)
        {
            this.Type = type;
            this.UserLocation = userLocation;
            this.SearchContextSize = searchContextSize;
            this.SearchContentTypes = searchContentTypes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWebSearchPreviewTool" /> class.
        /// </summary>
        public BetaWebSearchPreviewTool()
        {
        }

    }
}