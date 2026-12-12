
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// To enable persistent reasoning, set `deadline` to `"24h"`, enable the `clock` tool, and omit `reasoning.effort` or set it to null. Tool results and mid-turn instructions keep the existing deadline. A new user turn after a final answer starts another 24 hours.
    /// </summary>
    public sealed partial class BetaPersistentReasoningParam
    {
        /// <summary>
        /// Allow up to 24 hours for the turn, including time spent waiting for tools. The `reasoning_deadline` item records the exact UTC cutoff.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deadline")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaPersistentReasoningParamDeadlineJsonConverter))]
        public global::tryAGI.OpenAI.BetaPersistentReasoningParamDeadline Deadline { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPersistentReasoningParam" /> class.
        /// </summary>
        /// <param name="deadline">
        /// Allow up to 24 hours for the turn, including time spent waiting for tools. The `reasoning_deadline` item records the exact UTC cutoff.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaPersistentReasoningParam(
            global::tryAGI.OpenAI.BetaPersistentReasoningParamDeadline deadline)
        {
            this.Deadline = deadline;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPersistentReasoningParam" /> class.
        /// </summary>
        public BetaPersistentReasoningParam()
        {
        }

    }
}