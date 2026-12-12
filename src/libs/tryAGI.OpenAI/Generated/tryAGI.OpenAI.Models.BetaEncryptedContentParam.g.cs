
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Opaque encrypted content that Responses API decrypts inside trusted model execution.
    /// </summary>
    public sealed partial class BetaEncryptedContentParam
    {
        /// <summary>
        /// The type of the input item. Always `encrypted_content`.<br/>
        /// Default Value: encrypted_content
        /// </summary>
        /// <default>"encrypted_content"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "encrypted_content";

        /// <summary>
        /// Opaque encrypted content.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encrypted_content")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EncryptedContent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaEncryptedContentParam" /> class.
        /// </summary>
        /// <param name="encryptedContent">
        /// Opaque encrypted content.
        /// </param>
        /// <param name="type">
        /// The type of the input item. Always `encrypted_content`.<br/>
        /// Default Value: encrypted_content
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaEncryptedContentParam(
            string encryptedContent,
            string type = "encrypted_content")
        {
            this.Type = type;
            this.EncryptedContent = encryptedContent ?? throw new global::System.ArgumentNullException(nameof(encryptedContent));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaEncryptedContentParam" /> class.
        /// </summary>
        public BetaEncryptedContentParam()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaEncryptedContentParam"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaEncryptedContentParam FromEncryptedContent(string encryptedContent)
        {
            return new BetaEncryptedContentParam
            {
                EncryptedContent = encryptedContent,
            };
        }

    }
}