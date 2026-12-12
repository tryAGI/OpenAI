
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaResponsesClientEventResponseCreateVariant3
    {
        /// <summary>
        /// Input for a response over WebSocket. User messages may reference temporary<br/>
        /// content buffers on this connection and lane.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaResponsesWebSocketInputJsonConverter))]
        public global::tryAGI.OpenAI.BetaResponsesWebSocketInput? Input { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponsesClientEventResponseCreateVariant3" /> class.
        /// </summary>
        /// <param name="input">
        /// Input for a response over WebSocket. User messages may reference temporary<br/>
        /// content buffers on this connection and lane.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResponsesClientEventResponseCreateVariant3(
            global::tryAGI.OpenAI.BetaResponsesWebSocketInput? input)
        {
            this.Input = input;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponsesClientEventResponseCreateVariant3" /> class.
        /// </summary>
        public BetaResponsesClientEventResponseCreateVariant3()
        {
        }

    }
}