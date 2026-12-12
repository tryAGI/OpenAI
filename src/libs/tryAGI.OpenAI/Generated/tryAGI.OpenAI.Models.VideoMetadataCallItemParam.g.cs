
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A request to return the source video's metadata.
    /// </summary>
    public sealed partial class VideoMetadataCallItemParam
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        /// Default Value: video_metadata_call
        /// </summary>
        /// <default>"video_metadata_call"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "video_metadata_call";

        /// <summary>
        /// Example: vmc_123
        /// </summary>
        /// <example>vmc_123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.VideoExecutionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.VideoExecution Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_id")]
        public string? VideoId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_id")]
        public string? FileId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMetadataCallItemParam" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="id">
        /// Example: vmc_123
        /// </param>
        /// <param name="execution"></param>
        /// <param name="videoId"></param>
        /// <param name="fileId"></param>
        /// <param name="type">
        /// Default Value: video_metadata_call
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoMetadataCallItemParam(
            string callId,
            string id,
            global::tryAGI.OpenAI.VideoExecution execution,
            string? videoId,
            string? fileId,
            string type = "video_metadata_call")
        {
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Execution = execution;
            this.VideoId = videoId;
            this.FileId = fileId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoMetadataCallItemParam" /> class.
        /// </summary>
        public VideoMetadataCallItemParam()
        {
        }

    }
}