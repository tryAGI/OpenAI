
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A request to read an interval of video. Only completed calls can be replayed.
    /// </summary>
    public sealed partial class BetaVideoReadCallItemParam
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
        /// Default Value: video_read_call
        /// </summary>
        /// <default>"video_read_call"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "video_read_call";

        /// <summary>
        /// Example: vrc_123
        /// </summary>
        /// <example>vrc_123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("compression")]
        public double? Compression { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frames")]
        public global::tryAGI.OpenAI.BetaVideoFrameOptionsParam? Frames { get; set; }

        /// <summary>
        /// Default Value: completed
        /// </summary>
        /// <default>"completed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string Status { get; set; } = "completed";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaVideoExecutionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.BetaVideoExecution Execution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double StartSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double EndSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modalities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaVideoModality> Modalities { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoReadCallItemParam" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="id">
        /// Example: vrc_123
        /// </param>
        /// <param name="execution"></param>
        /// <param name="startSeconds"></param>
        /// <param name="endSeconds"></param>
        /// <param name="modalities"></param>
        /// <param name="agent"></param>
        /// <param name="videoId"></param>
        /// <param name="fileId"></param>
        /// <param name="compression"></param>
        /// <param name="frames"></param>
        /// <param name="type">
        /// Default Value: video_read_call
        /// </param>
        /// <param name="status">
        /// Default Value: completed
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaVideoReadCallItemParam(
            string callId,
            string id,
            global::tryAGI.OpenAI.BetaVideoExecution execution,
            double startSeconds,
            double endSeconds,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaVideoModality> modalities,
            global::tryAGI.OpenAI.BetaAgentTagParam? agent,
            string? videoId,
            string? fileId,
            double? compression,
            global::tryAGI.OpenAI.BetaVideoFrameOptionsParam? frames,
            string type = "video_read_call",
            string status = "completed")
        {
            this.Agent = agent;
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.VideoId = videoId;
            this.FileId = fileId;
            this.Compression = compression;
            this.Frames = frames;
            this.Status = status;
            this.Execution = execution;
            this.StartSeconds = startSeconds;
            this.EndSeconds = endSeconds;
            this.Modalities = modalities ?? throw new global::System.ArgumentNullException(nameof(modalities));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoReadCallItemParam" /> class.
        /// </summary>
        public BetaVideoReadCallItemParam()
        {
        }

    }
}