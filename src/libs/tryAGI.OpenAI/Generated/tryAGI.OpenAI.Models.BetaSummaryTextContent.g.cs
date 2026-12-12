
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A summary text from the model.
    /// </summary>
    public sealed partial class BetaSummaryTextContent
    {
        /// <summary>
        /// The type of the object. Always `summary_text`.<br/>
        /// Default Value: summary_text
        /// </summary>
        /// <default>"summary_text"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "summary_text";

        /// <summary>
        /// A summary of the reasoning output from the model so far.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSummaryTextContent" /> class.
        /// </summary>
        /// <param name="text">
        /// A summary of the reasoning output from the model so far.
        /// </param>
        /// <param name="type">
        /// The type of the object. Always `summary_text`.<br/>
        /// Default Value: summary_text
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaSummaryTextContent(
            string text,
            string type = "summary_text")
        {
            this.Type = type;
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSummaryTextContent" /> class.
        /// </summary>
        public BetaSummaryTextContent()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaSummaryTextContent"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaSummaryTextContent FromText(string text)
        {
            return new BetaSummaryTextContent
            {
                Text = text,
            };
        }

    }
}