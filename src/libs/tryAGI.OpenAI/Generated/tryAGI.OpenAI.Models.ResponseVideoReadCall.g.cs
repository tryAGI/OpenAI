
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponseVideoReadCall
    {
        /// <summary>
        /// Default Value: video_read_call
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ResponseVideoReadCallType.VideoReadCall</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoReadCallTypeJsonConverter))]
        public global::tryAGI.OpenAI.ResponseVideoReadCallType Type { get; set; } = global::tryAGI.OpenAI.ResponseVideoReadCallType.VideoReadCall;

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoReadCallExecutionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ResponseVideoReadCallExecution Execution { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoReadCallStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ResponseVideoReadCallStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modalities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponseVideoReadCallModalitie> Modalities { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frames")]
        public global::tryAGI.OpenAI.ResponseVideoFrameOptions? Frames { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("compression")]
        public double? Compression { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseVideoReadCall" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="callId"></param>
        /// <param name="execution"></param>
        /// <param name="startSeconds"></param>
        /// <param name="endSeconds"></param>
        /// <param name="status"></param>
        /// <param name="modalities"></param>
        /// <param name="fileId"></param>
        /// <param name="videoId"></param>
        /// <param name="frames"></param>
        /// <param name="compression"></param>
        /// <param name="type">
        /// Default Value: video_read_call
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponseVideoReadCall(
            string id,
            string callId,
            global::tryAGI.OpenAI.ResponseVideoReadCallExecution execution,
            double startSeconds,
            double endSeconds,
            global::tryAGI.OpenAI.ResponseVideoReadCallStatus status,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ResponseVideoReadCallModalitie> modalities,
            string? fileId,
            string? videoId,
            global::tryAGI.OpenAI.ResponseVideoFrameOptions? frames,
            double? compression,
            global::tryAGI.OpenAI.ResponseVideoReadCallType type = global::tryAGI.OpenAI.ResponseVideoReadCallType.VideoReadCall)
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Execution = execution;
            this.FileId = fileId;
            this.VideoId = videoId;
            this.StartSeconds = startSeconds;
            this.EndSeconds = endSeconds;
            this.Status = status;
            this.Modalities = modalities ?? throw new global::System.ArgumentNullException(nameof(modalities));
            this.Frames = frames;
            this.Compression = compression;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseVideoReadCall" /> class.
        /// </summary>
        public ResponseVideoReadCall()
        {
        }

    }
}