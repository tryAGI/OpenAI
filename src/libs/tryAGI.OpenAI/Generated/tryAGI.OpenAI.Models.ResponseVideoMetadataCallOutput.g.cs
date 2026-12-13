
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponseVideoMetadataCallOutput
    {
        /// <summary>
        /// Default Value: video_metadata_call_output
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ResponseVideoMetadataCallOutputType.VideoMetadataCallOutput</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoMetadataCallOutputTypeJsonConverter))]
        public global::tryAGI.OpenAI.ResponseVideoMetadataCallOutputType Type { get; set; } = global::tryAGI.OpenAI.ResponseVideoMetadataCallOutputType.VideoMetadataCallOutput;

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoMetadataCallOutputExecutionJsonConverter))]
        public global::tryAGI.OpenAI.ResponseVideoMetadataCallOutputExecution? Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoMetadataResultJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ResponseVideoMetadataResult Output { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseVideoMetadataCallOutput" /> class.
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
        public ResponseVideoMetadataCallOutput(
            string callId,
            global::tryAGI.OpenAI.ResponseVideoMetadataResult output,
            string? id,
            global::tryAGI.OpenAI.ResponseVideoMetadataCallOutputExecution? execution,
            global::tryAGI.OpenAI.ResponseVideoMetadataCallOutputType type = global::tryAGI.OpenAI.ResponseVideoMetadataCallOutputType.VideoMetadataCallOutput)
        {
            this.Type = type;
            this.Id = id;
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Execution = execution;
            this.Output = output;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseVideoMetadataCallOutput" /> class.
        /// </summary>
        public ResponseVideoMetadataCallOutput()
        {
        }

    }
}