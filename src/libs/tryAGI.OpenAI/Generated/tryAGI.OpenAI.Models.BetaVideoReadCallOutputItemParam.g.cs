
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Media or a diagnostic supplied in response to a video read call.
    /// </summary>
    public sealed partial class BetaVideoReadCallOutputItemParam
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::tryAGI.OpenAI.BetaAgentTagParam? Agent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        /// Default Value: video_read_call_output
        /// </summary>
        /// <default>"video_read_call_output"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "video_read_call_output";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaVideoExecutionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.BetaVideoExecution Execution { get; set; }

        /// <summary>
        /// The tool finished processing the call and returned media or a diagnostic.<br/>
        /// Default Value: completed
        /// </summary>
        /// <default>"completed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string Status { get; set; } = "completed";

        /// <summary>
        /// Return a diagnostic string if the requested media could not be read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.OneOfJsonConverter<global::tryAGI.OpenAI.BetaVideoMediaParam, string>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.OneOf<global::tryAGI.OpenAI.BetaVideoMediaParam, string> Output { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoReadCallOutputItemParam" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="execution"></param>
        /// <param name="output">
        /// Return a diagnostic string if the requested media could not be read.
        /// </param>
        /// <param name="agent"></param>
        /// <param name="id"></param>
        /// <param name="type">
        /// Default Value: video_read_call_output
        /// </param>
        /// <param name="status">
        /// The tool finished processing the call and returned media or a diagnostic.<br/>
        /// Default Value: completed
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaVideoReadCallOutputItemParam(
            string callId,
            global::tryAGI.OpenAI.BetaVideoExecution execution,
            global::tryAGI.OpenAI.OneOf<global::tryAGI.OpenAI.BetaVideoMediaParam, string> output,
            global::tryAGI.OpenAI.BetaAgentTagParam? agent,
            string? id,
            string type = "video_read_call_output",
            string status = "completed")
        {
            this.Agent = agent;
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Type = type;
            this.Id = id;
            this.Execution = execution;
            this.Status = status;
            this.Output = output;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoReadCallOutputItemParam" /> class.
        /// </summary>
        public BetaVideoReadCallOutputItemParam()
        {
        }

    }
}