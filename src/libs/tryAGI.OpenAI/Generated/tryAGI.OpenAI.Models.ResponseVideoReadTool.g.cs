
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResponseVideoReadTool
    {
        /// <summary>
        /// Default Value: video_read
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ResponseVideoReadToolType.VideoRead</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoReadToolTypeJsonConverter))]
        public global::tryAGI.OpenAI.ResponseVideoReadToolType Type { get; set; } = global::tryAGI.OpenAI.ResponseVideoReadToolType.VideoRead;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ResponseVideoReadToolExecutionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ResponseVideoReadToolExecution Execution { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseVideoReadTool" /> class.
        /// </summary>
        /// <param name="execution"></param>
        /// <param name="type">
        /// Default Value: video_read
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResponseVideoReadTool(
            global::tryAGI.OpenAI.ResponseVideoReadToolExecution execution,
            global::tryAGI.OpenAI.ResponseVideoReadToolType type = global::tryAGI.OpenAI.ResponseVideoReadToolType.VideoRead)
        {
            this.Type = type;
            this.Execution = execution;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResponseVideoReadTool" /> class.
        /// </summary>
        public ResponseVideoReadTool()
        {
        }

        /// <summary>
        /// Creates a new <see cref="ResponseVideoReadTool"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static ResponseVideoReadTool FromExecution(global::tryAGI.OpenAI.ResponseVideoReadToolExecution execution)
        {
            return new ResponseVideoReadTool
            {
                Execution = execution,
            };
        }

    }
}