
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Request level image options.
    /// </summary>
    public sealed partial class BetaImageOptionsParam
    {
        /// <summary>
        /// Controls image context compression. The default, `auto`, depends on the model, transport, and input. WebSocket and HTTP requests can represent the same tool images differently, reducing prompt cache reuse. When replaying history with the same model, pass the `enabled` or `disabled` value from the earlier response's `image.context_compression` field, if present. Models that don't support compression reject `enabled`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context_compression")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaImageContextCompressionJsonConverter))]
        public global::tryAGI.OpenAI.BetaImageContextCompression? ContextCompression { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaImageOptionsParam" /> class.
        /// </summary>
        /// <param name="contextCompression">
        /// Controls image context compression. The default, `auto`, depends on the model, transport, and input. WebSocket and HTTP requests can represent the same tool images differently, reducing prompt cache reuse. When replaying history with the same model, pass the `enabled` or `disabled` value from the earlier response's `image.context_compression` field, if present. Models that don't support compression reject `enabled`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaImageOptionsParam(
            global::tryAGI.OpenAI.BetaImageContextCompression? contextCompression)
        {
            this.ContextCompression = contextCompression;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaImageOptionsParam" /> class.
        /// </summary>
        public BetaImageOptionsParam()
        {
        }

    }
}