
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class VideoReferenceParamDiscriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("execution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.VideoReferenceParamDiscriminatorExecutionJsonConverter))]
        public global::tryAGI.OpenAI.VideoReferenceParamDiscriminatorExecution? Execution { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReferenceParamDiscriminator" /> class.
        /// </summary>
        /// <param name="execution"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public VideoReferenceParamDiscriminator(
            global::tryAGI.OpenAI.VideoReferenceParamDiscriminatorExecution? execution)
        {
            this.Execution = execution;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoReferenceParamDiscriminator" /> class.
        /// </summary>
        public VideoReferenceParamDiscriminator()
        {
        }

    }
}