
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Generates ordinary text without a structured-output constraint.
    /// </summary>
    public sealed partial class TextFormatResourceText
    {
        /// <summary>
        /// The type of the object. Always `text`.<br/>
        /// Default Value: text
        /// </summary>
        /// <default>"text"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "text";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TextFormatResourceText" /> class.
        /// </summary>
        /// <param name="type">
        /// The type of the object. Always `text`.<br/>
        /// Default Value: text
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TextFormatResourceText(
            string type = "text")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TextFormatResourceText" /> class.
        /// </summary>
        public TextFormatResourceText()
        {
        }

    }
}