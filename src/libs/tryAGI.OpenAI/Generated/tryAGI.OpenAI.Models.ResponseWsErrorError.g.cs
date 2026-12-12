
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponseWsErrorError
    {
        /// <summary>
        /// Optional context for a content buffer error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("details")]
        public global::tryAGI.OpenAI.ResponseWsErrorErrorDetails? Details { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseWsErrorError" /> class.
        /// </summary>
        /// <param name="details">
        /// Optional context for a content buffer error.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponseWsErrorError(
            global::tryAGI.OpenAI.ResponseWsErrorErrorDetails? details)
        {
            this.Details = details;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseWsErrorError" /> class.
        /// </summary>
        public ResponseWsErrorError()
        {
        }

    }
}