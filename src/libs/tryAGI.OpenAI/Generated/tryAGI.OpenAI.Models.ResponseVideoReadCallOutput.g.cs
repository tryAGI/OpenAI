
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponseVideoReadCallOutput
    {
        /// <summary>
        /// Default Value: video_read_call_output
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ResponseVideoReadCallOutputType.VideoReadCallOutput</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoReadCallOutputTypeJsonConverter))]
        public global::tryAGI.OpenAI.ResponseVideoReadCallOutputType Type { get; set; } = global::tryAGI.OpenAI.ResponseVideoReadCallOutputType.VideoReadCallOutput;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoReadCallOutputExecutionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ResponseVideoReadCallOutputExecution Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoReadResultJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ResponseVideoReadResult Output { get; set; }

        /// <summary>
        /// Default Value: completed
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ResponseVideoReadCallOutputStatus.Completed</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoReadCallOutputStatusJsonConverter))]
        public global::tryAGI.OpenAI.ResponseVideoReadCallOutputStatus Status { get; set; } = global::tryAGI.OpenAI.ResponseVideoReadCallOutputStatus.Completed;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseVideoReadCallOutput" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="execution"></param>
        /// <param name="output"></param>
        /// <param name="id"></param>
        /// <param name="type">
        /// Default Value: video_read_call_output
        /// </param>
        /// <param name="status">
        /// Default Value: completed
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponseVideoReadCallOutput(
            string callId,
            global::tryAGI.OpenAI.ResponseVideoReadCallOutputExecution execution,
            global::tryAGI.OpenAI.ResponseVideoReadResult output,
            string? id,
            global::tryAGI.OpenAI.ResponseVideoReadCallOutputType type = global::tryAGI.OpenAI.ResponseVideoReadCallOutputType.VideoReadCallOutput,
            global::tryAGI.OpenAI.ResponseVideoReadCallOutputStatus status = global::tryAGI.OpenAI.ResponseVideoReadCallOutputStatus.Completed)
        {
            this.Type = type;
            this.Id = id;
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Execution = execution;
            this.Output = output;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseVideoReadCallOutput" /> class.
        /// </summary>
        public ResponseVideoReadCallOutput()
        {
        }

    }
}