
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Source video metadata or a diagnostic from a server metadata call.
    /// </summary>
    public sealed partial class VideoMetadataCallOutputItemParam
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        /// Default Value: video_metadata_call_output
        /// </summary>
        /// <default>"video_metadata_call_output"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "video_metadata_call_output";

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
        public global::tryAGI.OpenAI.VideoExecution? Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.OneOfJsonConverter<global::tryAGI.OpenAI.VideoMetadataParam, string>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.OneOf<global::tryAGI.OpenAI.VideoMetadataParam, string> Output { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMetadataCallOutputItemParam" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="output"></param>
        /// <param name="id"></param>
        /// <param name="execution"></param>
        /// <param name="type">
        /// Default Value: video_metadata_call_output
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoMetadataCallOutputItemParam(
            string callId,
            global::tryAGI.OpenAI.OneOf<global::tryAGI.OpenAI.VideoMetadataParam, string> output,
            string? id,
            global::tryAGI.OpenAI.VideoExecution? execution,
            string type = "video_metadata_call_output")
        {
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Type = type;
            this.Id = id;
            this.Execution = execution;
            this.Output = output;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMetadataCallOutputItemParam" /> class.
        /// </summary>
        public VideoMetadataCallOutputItemParam()
        {
        }

    }
}