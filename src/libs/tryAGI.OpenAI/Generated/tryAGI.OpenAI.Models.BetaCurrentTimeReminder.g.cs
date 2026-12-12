
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A reminder of the current UTC time that the server supplied to the model.
    /// </summary>
    public sealed partial class BetaCurrentTimeReminder
    {
        /// <summary>
        /// The agent that produced this item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::tryAGI.OpenAI.BetaAgentTag? Agent { get; set; }

        /// <summary>
        /// Default Value: current_time_reminder
        /// </summary>
        /// <default>"current_time_reminder"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "current_time_reminder";

        /// <summary>
        ///
        /// </summary>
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
        /// Initializes a new instance of the <see cref="BetaCurrentTimeReminder" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="currentTime">
        /// RFC 3339 timestamp in UTC.
        /// </param>
        /// <param name="agent">
        /// The agent that produced this item.
        /// </param>
        /// <param name="type">
        /// Default Value: current_time_reminder
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCurrentTimeReminder(
            string id,
            string currentTime,
            global::tryAGI.OpenAI.BetaAgentTag? agent,
            string type = "current_time_reminder")
        {
            this.Agent = agent;
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.CurrentTime = currentTime ?? throw new global::System.ArgumentNullException(nameof(currentTime));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCurrentTimeReminder" /> class.
        /// </summary>
        public BetaCurrentTimeReminder()
        {
        }

    }
}