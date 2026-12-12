
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Search the Internet for sources related to the prompt. Learn more about the<br/>
    /// [web search tool](https://developers.openai.com/api/docs/guides/tools-web-search).
    /// </summary>
    public sealed partial class WebSearchTool
    {
        /// <summary>
        /// The type of the web search tool. One of `web_search` or `web_search_2025_08_26`.<br/>
        /// Default Value: web_search
        /// </summary>
        /// <default>global::tryAGI.OpenAI.WebSearchToolType.WebSearch</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.WebSearchToolTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.WebSearchToolType Type { get; set; } = global::tryAGI.OpenAI.WebSearchToolType.WebSearch;

        /// <summary>
        /// Allow live internet access for web search. Defaults to true when omitted. When false, the web search tool runs in offline/cache-only mode and will not fetch new external content.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("external_web_access")]
        public bool? ExternalWebAccess { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filters")]
        public global::tryAGI.OpenAI.WebSearchToolFilters? Filters { get; set; }

        /// <summary>
        /// The approximate location of the user. If omitted or null, defaults to the<br/>
        /// United States. To avoid this fallback, pass `{"type": "approximate"}` without<br/>
        /// location fields. To localize results, provide the relevant location fields.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_location")]
        public global::tryAGI.OpenAI.WebSearchApproximateLocationWebSearchApproximateLocation1? UserLocation { get; set; }

        /// <summary>
        /// High level guidance for the amount of context window space to use for the search. One of `low`, `medium`, or `high`. `medium` is the default.<br/>
        /// Default Value: medium
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("search_context_size")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.WebSearchToolSearchContextSizeJsonConverter))]
        public global::tryAGI.OpenAI.WebSearchToolSearchContextSize? SearchContextSize { get; set; }

        /// <summary>
        /// The content types to include in web search results.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("search_content_types")]
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SearchContentType>? SearchContentTypes { get; set; }

        /// <summary>
        /// Image settings applied to web search.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_settings")]
        public global::tryAGI.OpenAI.WebSearchImageSettingsParam? ImageSettings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WebSearchTool" /> class.
        /// </summary>
        /// <param name="type">
        /// The type of the web search tool. One of `web_search` or `web_search_2025_08_26`.<br/>
        /// Default Value: web_search
        /// </param>
        /// <param name="externalWebAccess">
        /// Allow live internet access for web search. Defaults to true when omitted. When false, the web search tool runs in offline/cache-only mode and will not fetch new external content.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="filters"></param>
        /// <param name="userLocation">
        /// The approximate location of the user. If omitted or null, defaults to the<br/>
        /// United States. To avoid this fallback, pass `{"type": "approximate"}` without<br/>
        /// location fields. To localize results, provide the relevant location fields.
        /// </param>
        /// <param name="searchContextSize">
        /// High level guidance for the amount of context window space to use for the search. One of `low`, `medium`, or `high`. `medium` is the default.<br/>
        /// Default Value: medium
        /// </param>
        /// <param name="searchContentTypes">
        /// The content types to include in web search results.
        /// </param>
        /// <param name="imageSettings">
        /// Image settings applied to web search.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WebSearchTool(
            global::tryAGI.OpenAI.WebSearchToolType type,
            bool? externalWebAccess,
            global::tryAGI.OpenAI.WebSearchToolFilters? filters,
            global::tryAGI.OpenAI.WebSearchApproximateLocationWebSearchApproximateLocation1? userLocation,
            global::tryAGI.OpenAI.WebSearchToolSearchContextSize? searchContextSize,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.SearchContentType>? searchContentTypes,
            global::tryAGI.OpenAI.WebSearchImageSettingsParam? imageSettings)
        {
            this.Type = type;
            this.ExternalWebAccess = externalWebAccess;
            this.Filters = filters;
            this.UserLocation = userLocation;
            this.SearchContextSize = searchContextSize;
            this.SearchContentTypes = searchContentTypes;
            this.ImageSettings = imageSettings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WebSearchTool" /> class.
        /// </summary>
        public WebSearchTool()
        {
        }

    }
}