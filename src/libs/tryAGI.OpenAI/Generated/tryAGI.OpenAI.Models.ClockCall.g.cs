
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A call to the hosted clock. The server provides the result automatically.
    /// </summary>
    public sealed partial class ClockCall
    {
        /// <summary>
        /// Default Value: clock_call
        /// </summary>
        /// <default>"clock_call"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "clock_call";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ClockCall" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="callId"></param>
        /// <param name="type">
        /// Default Value: clock_call
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ClockCall(
            string id,
            string callId,
            string type = "clock_call")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClockCall" /> class.
        /// </summary>
        public ClockCall()
        {
        }

    }
}