
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Media or a diagnostic supplied in response to a video read call.
    /// </summary>
    public sealed partial class VideoReadCallOutputItemParam
    {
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.VideoExecutionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.VideoExecution Execution { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.OneOfJsonConverter<global::tryAGI.OpenAI.VideoMediaParam, string>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.OneOf<global::tryAGI.OpenAI.VideoMediaParam, string> Output { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReadCallOutputItemParam" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="execution"></param>
        /// <param name="output">
        /// Return a diagnostic string if the requested media could not be read.
        /// </param>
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
        public VideoReadCallOutputItemParam(
            string callId,
            global::tryAGI.OpenAI.VideoExecution execution,
            global::tryAGI.OpenAI.OneOf<global::tryAGI.OpenAI.VideoMediaParam, string> output,
            string? id,
            string type = "video_read_call_output",
            string status = "completed")
        {
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Type = type;
            this.Id = id;
            this.Execution = execution;
            this.Status = status;
            this.Output = output;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReadCallOutputItemParam" /> class.
        /// </summary>
        public VideoReadCallOutputItemParam()
        {
        }

    }
}