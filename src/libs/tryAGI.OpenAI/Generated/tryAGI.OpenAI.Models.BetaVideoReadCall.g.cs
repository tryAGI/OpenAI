
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A request to read an interval of video.
    /// </summary>
    public sealed partial class BetaVideoReadCall
    {
        /// <summary>
        /// The agent that produced this item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::tryAGI.OpenAI.BetaAgentTag? Agent { get; set; }

        /// <summary>
        /// Default Value: video_read_call
        /// </summary>
        /// <default>"video_read_call"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "video_read_call";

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
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaFunctionCallStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.BetaFunctionCallStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaVideoExecutionJsonConverter))]
        public global::tryAGI.OpenAI.BetaVideoExecution? Execution { get; set; }

        /// <summary>
        /// The uploaded video file ID for a server read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file_id")]
        public string? FileId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_id")]
        public string? VideoId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_seconds")]
        public double? StartSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_seconds")]
        public double? EndSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("compression")]
        public double? Compression { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modalities")]
        public global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaVideoModality>? Modalities { get; set; }

        /// <summary>
        /// Frame sampling, resizing, and crop options for a video read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frames")]
        public global::tryAGI.OpenAI.BetaVideoFrameOptions? Frames { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoReadCall" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="callId"></param>
        /// <param name="status"></param>
        /// <param name="agent">
        /// The agent that produced this item.
        /// </param>
        /// <param name="execution"></param>
        /// <param name="fileId">
        /// The uploaded video file ID for a server read.
        /// </param>
        /// <param name="videoId"></param>
        /// <param name="startSeconds"></param>
        /// <param name="endSeconds"></param>
        /// <param name="compression"></param>
        /// <param name="modalities"></param>
        /// <param name="frames">
        /// Frame sampling, resizing, and crop options for a video read.
        /// </param>
        /// <param name="type">
        /// Default Value: video_read_call
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaVideoReadCall(
            string id,
            string callId,
            global::tryAGI.OpenAI.BetaFunctionCallStatus status,
            global::tryAGI.OpenAI.BetaAgentTag? agent,
            global::tryAGI.OpenAI.BetaVideoExecution? execution,
            string? fileId,
            string? videoId,
            double? startSeconds,
            double? endSeconds,
            double? compression,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaVideoModality>? modalities,
            global::tryAGI.OpenAI.BetaVideoFrameOptions? frames,
            string type = "video_read_call")
        {
            this.Agent = agent;
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Status = status;
            this.Execution = execution;
            this.FileId = fileId;
            this.VideoId = videoId;
            this.StartSeconds = startSeconds;
            this.EndSeconds = endSeconds;
            this.Compression = compression;
            this.Modalities = modalities;
            this.Frames = frames;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaVideoReadCall" /> class.
        /// </summary>
        public BetaVideoReadCall()
        {
        }

    }
}