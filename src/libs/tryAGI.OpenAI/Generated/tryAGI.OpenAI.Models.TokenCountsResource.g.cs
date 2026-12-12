
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Example: {"object":"response.input_tokens","input_tokens":123}
    /// </summary>
    public sealed partial class TokenCountsResource
    {
        /// <summary>
        /// Default Value: response.input_tokens
        /// </summary>
        /// <default>"response.input_tokens"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string Object { get; set; } = "response.input_tokens";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_tokens")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InputTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TokenCountsResource" /> class.
        /// </summary>
        /// <param name="inputTokens"></param>
        /// <param name="object">
        /// Default Value: response.input_tokens
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TokenCountsResource(
            int inputTokens,
            string @object = "response.input_tokens")
        {
            this.Object = @object;
            this.InputTokens = inputTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TokenCountsResource" /> class.
        /// </summary>
        public TokenCountsResource()
        {
        }

        /// <summary>
        /// Creates a new <see cref="TokenCountsResource"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static TokenCountsResource FromInputTokens(int inputTokens)
        {
            return new TokenCountsResource
            {
                InputTokens = inputTokens,
            };
        }

    }
}