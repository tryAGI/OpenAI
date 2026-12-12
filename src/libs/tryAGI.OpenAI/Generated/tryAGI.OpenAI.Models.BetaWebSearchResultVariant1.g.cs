
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaWebSearchResultVariant1
    {
        /// <summary>
        /// Default Value: text_result
        /// </summary>
        /// <default>"text_result"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "text_result";

        /// <summary>
        /// The URL of the webpage result.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// The title of the webpage result.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// The snippet of the webpage result.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("snippet")]
        public string? Snippet { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWebSearchResultVariant1" /> class.
        /// </summary>
        /// <param name="url">
        /// The URL of the webpage result.
        /// </param>
        /// <param name="title">
        /// The title of the webpage result.
        /// </param>
        /// <param name="snippet">
        /// The snippet of the webpage result.
        /// </param>
        /// <param name="type">
        /// Default Value: text_result
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaWebSearchResultVariant1(
            string? url,
            string? title,
            string? snippet,
            string type = "text_result")
        {
            this.Type = type;
            this.Url = url;
            this.Title = title;
            this.Snippet = snippet;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWebSearchResultVariant1" /> class.
        /// </summary>
        public BetaWebSearchResultVariant1()
        {
        }

    }
}