
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Reasoning text from the model.
    /// </summary>
    public sealed partial class ReasoningTextContent
    {
        /// <summary>
        /// The type of the reasoning text. Always `reasoning_text`.<br/>
        /// Default Value: reasoning_text
        /// </summary>
        /// <default>"reasoning_text"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "reasoning_text";

        /// <summary>
        /// The reasoning text from the model.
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
        /// Initializes a new instance of the <see cref="ReasoningTextContent" /> class.
        /// </summary>
        /// <param name="text">
        /// The reasoning text from the model.
        /// </param>
        /// <param name="type">
        /// The type of the reasoning text. Always `reasoning_text`.<br/>
        /// Default Value: reasoning_text
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReasoningTextContent(
            string text,
            string type = "reasoning_text")
        {
            this.Type = type;
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReasoningTextContent" /> class.
        /// </summary>
        public ReasoningTextContent()
        {
        }

        /// <summary>
        /// Creates a new <see cref="ReasoningTextContent"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static ReasoningTextContent FromText(string text)
        {
            return new ReasoningTextContent
            {
                Text = text,
            };
        }

    }
}