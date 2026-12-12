
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A collection of keypresses the model would like to perform.
    /// </summary>
    public sealed partial class BetaKeyPressAction
    {
        /// <summary>
        /// Specifies the event type. For a keypress action, this property is always set to `keypress`.<br/>
        /// Default Value: keypress
        /// </summary>
        /// <default>"keypress"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "keypress";

        /// <summary>
        /// The combination of keys the model is requesting to be pressed. This is an array of strings, each representing a key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keys")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Keys { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaKeyPressAction" /> class.
        /// </summary>
        /// <param name="keys">
        /// The combination of keys the model is requesting to be pressed. This is an array of strings, each representing a key.
        /// </param>
        /// <param name="type">
        /// Specifies the event type. For a keypress action, this property is always set to `keypress`.<br/>
        /// Default Value: keypress
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaKeyPressAction(
            global::System.Collections.Generic.IList<string> keys,
            string type = "keypress")
        {
            this.Type = type;
            this.Keys = keys ?? throw new global::System.ArgumentNullException(nameof(keys));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaKeyPressAction" /> class.
        /// </summary>
        public BetaKeyPressAction()
        {
        }

    }
}