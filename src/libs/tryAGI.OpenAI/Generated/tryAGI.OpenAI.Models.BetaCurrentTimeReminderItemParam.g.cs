
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaCurrentTimeReminderItemParam
    {
        /// <summary>
        /// Default Value: current_time_reminder
        /// </summary>
        /// <default>"current_time_reminder"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "current_time_reminder";

        /// <summary>
        /// Example: ctr_123
        /// </summary>
        /// <example>ctr_123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// RFC 3339 timestamp in UTC.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_time")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CurrentTime { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCurrentTimeReminderItemParam" /> class.
        /// </summary>
        /// <param name="id">
        /// Example: ctr_123
        /// </param>
        /// <param name="currentTime">
        /// RFC 3339 timestamp in UTC.
        /// </param>
        /// <param name="type">
        /// Default Value: current_time_reminder
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCurrentTimeReminderItemParam(
            string id,
            string currentTime,
            string type = "current_time_reminder")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.CurrentTime = currentTime ?? throw new global::System.ArgumentNullException(nameof(currentTime));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCurrentTimeReminderItemParam" /> class.
        /// </summary>
        public BetaCurrentTimeReminderItemParam()
        {
        }

    }
}