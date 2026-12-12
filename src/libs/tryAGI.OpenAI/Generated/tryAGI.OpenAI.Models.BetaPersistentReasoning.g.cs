
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaPersistentReasoning
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deadline")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaPersistentReasoningDeadlineJsonConverter))]
        public global::tryAGI.OpenAI.BetaPersistentReasoningDeadline Deadline { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPersistentReasoning" /> class.
        /// </summary>
        /// <param name="deadline"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaPersistentReasoning(
            global::tryAGI.OpenAI.BetaPersistentReasoningDeadline deadline)
        {
            this.Deadline = deadline;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPersistentReasoning" /> class.
        /// </summary>
        public BetaPersistentReasoning()
        {
        }

    }
}