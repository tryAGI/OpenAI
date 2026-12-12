
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The UTC deadline for the current turn of persistent reasoning.
    /// </summary>
    public sealed partial class BetaReasoningDeadline
    {
        /// <summary>
        /// The agent that produced this item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::tryAGI.OpenAI.BetaAgentTag? Agent { get; set; }

        /// <summary>
        /// Default Value: reasoning_deadline
        /// </summary>
        /// <default>"reasoning_deadline"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "reasoning_deadline";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// RFC 3339 timestamp in UTC.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deadline")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Deadline { get; set; }

        /// <summary>
        /// `activated` starts persistent reasoning, `turn_start` renews it for a new user turn after a final answer, and `updated` records an explicit renewal.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaReasoningDeadlineReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.BetaReasoningDeadlineReason Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReasoningDeadline" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="deadline">
        /// RFC 3339 timestamp in UTC.
        /// </param>
        /// <param name="reason">
        /// `activated` starts persistent reasoning, `turn_start` renews it for a new user turn after a final answer, and `updated` records an explicit renewal.
        /// </param>
        /// <param name="agent">
        /// The agent that produced this item.
        /// </param>
        /// <param name="type">
        /// Default Value: reasoning_deadline
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaReasoningDeadline(
            string id,
            string deadline,
            global::tryAGI.OpenAI.BetaReasoningDeadlineReason reason,
            global::tryAGI.OpenAI.BetaAgentTag? agent,
            string type = "reasoning_deadline")
        {
            this.Agent = agent;
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Deadline = deadline ?? throw new global::System.ArgumentNullException(nameof(deadline));
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReasoningDeadline" /> class.
        /// </summary>
        public BetaReasoningDeadline()
        {
        }

    }
}