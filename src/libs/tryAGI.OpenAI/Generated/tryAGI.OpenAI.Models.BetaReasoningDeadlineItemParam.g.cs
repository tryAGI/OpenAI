
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaReasoningDeadlineItemParam
    {
        /// <summary>
        /// Default Value: reasoning_deadline
        /// </summary>
        /// <default>"reasoning_deadline"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "reasoning_deadline";

        /// <summary>
        /// Example: rd_123
        /// </summary>
        /// <example>rd_123</example>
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
        ///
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
        /// Initializes a new instance of the <see cref="BetaReasoningDeadlineItemParam" /> class.
        /// </summary>
        /// <param name="id">
        /// Example: rd_123
        /// </param>
        /// <param name="deadline">
        /// RFC 3339 timestamp in UTC.
        /// </param>
        /// <param name="reason"></param>
        /// <param name="type">
        /// Default Value: reasoning_deadline
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaReasoningDeadlineItemParam(
            string id,
            string deadline,
            global::tryAGI.OpenAI.BetaReasoningDeadlineReason reason,
            string type = "reasoning_deadline")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Deadline = deadline ?? throw new global::System.ArgumentNullException(nameof(deadline));
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReasoningDeadlineItemParam" /> class.
        /// </summary>
        public BetaReasoningDeadlineItemParam()
        {
        }

    }
}