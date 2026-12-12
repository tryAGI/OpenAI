
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SessionOutputTextParamOutputText
    {
        /// <summary>
        /// The type of the object. Always `output_text`.<br/>
        /// Default Value: output_text
        /// </summary>
        /// <default>"output_text"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "output_text";

        /// <summary>
        ///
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
        /// Initializes a new instance of the <see cref="SessionOutputTextParamOutputText" /> class.
        /// </summary>
        /// <param name="text"></param>
        /// <param name="type">
        /// The type of the object. Always `output_text`.<br/>
        /// Default Value: output_text
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SessionOutputTextParamOutputText(
            string text,
            string type = "output_text")
        {
            this.Type = type;
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionOutputTextParamOutputText" /> class.
        /// </summary>
        public SessionOutputTextParamOutputText()
        {
        }

        /// <summary>
        /// Creates a new <see cref="SessionOutputTextParamOutputText"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static SessionOutputTextParamOutputText FromText(string text)
        {
            return new SessionOutputTextParamOutputText
            {
                Text = text,
            };
        }

    }
}