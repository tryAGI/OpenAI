
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Another web search action.
    /// </summary>
    public sealed partial class WebSearchActionResourceOther
    {
        /// <summary>
        /// The type of the object. Always `other`.<br/>
        /// Default Value: other
        /// </summary>
        /// <default>"other"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "other";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WebSearchActionResourceOther" /> class.
        /// </summary>
        /// <param name="type">
        /// The type of the object. Always `other`.<br/>
        /// Default Value: other
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WebSearchActionResourceOther(
            string type = "other")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WebSearchActionResourceOther" /> class.
        /// </summary>
        public WebSearchActionResourceOther()
        {
        }

    }
}