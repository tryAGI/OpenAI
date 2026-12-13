
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponseVideoMetadataCall
    {
        /// <summary>
        /// Default Value: video_metadata_call
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ResponseVideoMetadataCallType.VideoMetadataCall</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoMetadataCallTypeJsonConverter))]
        public global::tryAGI.OpenAI.ResponseVideoMetadataCallType Type { get; set; } = global::tryAGI.OpenAI.ResponseVideoMetadataCallType.VideoMetadataCall;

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoMetadataCallExecutionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ResponseVideoMetadataCallExecution Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_id")]
        public string? FileId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_id")]
        public string? VideoId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseVideoMetadataCall" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="callId"></param>
        /// <param name="execution"></param>
        /// <param name="fileId"></param>
        /// <param name="videoId"></param>
        /// <param name="type">
        /// Default Value: video_metadata_call
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponseVideoMetadataCall(
            string id,
            string callId,
            global::tryAGI.OpenAI.ResponseVideoMetadataCallExecution execution,
            string? fileId,
            string? videoId,
            global::tryAGI.OpenAI.ResponseVideoMetadataCallType type = global::tryAGI.OpenAI.ResponseVideoMetadataCallType.VideoMetadataCall)
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Execution = execution;
            this.FileId = fileId;
            this.VideoId = videoId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseVideoMetadataCall" /> class.
        /// </summary>
        public ResponseVideoMetadataCall()
        {
        }

    }
}