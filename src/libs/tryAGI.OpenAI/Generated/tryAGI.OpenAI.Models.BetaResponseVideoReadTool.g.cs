
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Reads metadata, frames, and audio from video references in user messages. Supply this tool once. Set `execution` on the tool and each new reference to the same value. With `server`, supply a Files API `file_id` on the reference. The service performs reads and includes calls and their outputs in the response. With `client`, supply a local `video_id` and fulfill the returned calls.<br/>
    /// Hosted reads require unrestricted processing and cannot be combined with tools that require a client handoff. In the beta Responses API, hosted reads also cannot be combined with `multi_agent.enabled: true`. Both modes support response creation and compaction. Neither mode supports Conversations, signed assistant history, or input token counting. Background requests require `store: false` and inline history without `previous_response_id`.<br/>
    /// For client reads with `store: true`, send the matching tool outputs with `previous_response_id` set to the response that requested them. With stateless HTTP, replay prior input and response items in order before appending the tool outputs. For hosted replay, include the original video reference and completed calls with their matching results in order. On a WebSocket connection, use `previous_response_id` on that same connection to continue an unstored response.<br/>
    /// The combined inline image and audio data in `input`, including data URL prefixes and encoded bytes, must be less than 512 MiB per request.
    /// </summary>
    public sealed partial class BetaResponseVideoReadTool
    {
        /// <summary>
        /// The tool type. Always `video_read`.<br/>
        /// Default Value: video_read
        /// </summary>
        /// <default>"video_read"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "video_read";

        /// <summary>
        /// Where to read the video source.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaVideoExecutionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.BetaVideoExecution Execution { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseVideoReadTool" /> class.
        /// </summary>
        /// <param name="execution">
        /// Where to read the video source.
        /// </param>
        /// <param name="type">
        /// The tool type. Always `video_read`.<br/>
        /// Default Value: video_read
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResponseVideoReadTool(
            global::tryAGI.OpenAI.BetaVideoExecution execution,
            string type = "video_read")
        {
            this.Type = type;
            this.Execution = execution;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResponseVideoReadTool" /> class.
        /// </summary>
        public BetaResponseVideoReadTool()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaResponseVideoReadTool"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaResponseVideoReadTool FromExecution(global::tryAGI.OpenAI.BetaVideoExecution execution)
        {
            return new BetaResponseVideoReadTool
            {
                Execution = execution,
            };
        }

    }
}