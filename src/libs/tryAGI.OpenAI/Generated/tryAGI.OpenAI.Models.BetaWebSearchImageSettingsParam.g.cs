
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Image settings applied to web search.
    /// </summary>
    public sealed partial class BetaWebSearchImageSettingsParam
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_results")]
        public int? MaxResults { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("caption")]
        public bool? Caption { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWebSearchImageSettingsParam" /> class.
        /// </summary>
        /// <param name="maxResults"></param>
        /// <param name="caption"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaWebSearchImageSettingsParam(
            int? maxResults,
            bool? caption)
        {
            this.MaxResults = maxResults;
            this.Caption = caption;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWebSearchImageSettingsParam" /> class.
        /// </summary>
        public BetaWebSearchImageSettingsParam()
        {
        }

    }
}