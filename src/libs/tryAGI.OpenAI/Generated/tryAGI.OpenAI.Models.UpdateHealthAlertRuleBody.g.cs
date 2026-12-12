
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateHealthAlertRuleBody
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ExpectedVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Update settings for the current condition type. To change the type, create a new alert rule.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("condition")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.Condition3JsonConverter))]
        public global::tryAGI.OpenAI.Condition3? Condition { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filters")]
        public global::tryAGI.OpenAI.AlertRuleFiltersParams? Filters { get; set; }

        /// <summary>
        /// Partially update notification settings. Omitted channels and fields retain their current values. An empty object resets both channels to disabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("notifications")]
        public global::tryAGI.OpenAI.UpdateAlertRuleNotificationsParams? Notifications { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateHealthAlertRuleBody" /> class.
        /// </summary>
        /// <param name="expectedVersion"></param>
        /// <param name="name"></param>
        /// <param name="enabled"></param>
        /// <param name="condition">
        /// Update settings for the current condition type. To change the type, create a new alert rule.
        /// </param>
        /// <param name="filters"></param>
        /// <param name="notifications">
        /// Partially update notification settings. Omitted channels and fields retain their current values. An empty object resets both channels to disabled.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateHealthAlertRuleBody(
            int expectedVersion,
            string? name,
            bool? enabled,
            global::tryAGI.OpenAI.Condition3? condition,
            global::tryAGI.OpenAI.AlertRuleFiltersParams? filters,
            global::tryAGI.OpenAI.UpdateAlertRuleNotificationsParams? notifications)
        {
            this.ExpectedVersion = expectedVersion;
            this.Name = name;
            this.Enabled = enabled;
            this.Condition = condition;
            this.Filters = filters;
            this.Notifications = notifications;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateHealthAlertRuleBody" /> class.
        /// </summary>
        public UpdateHealthAlertRuleBody()
        {
        }

    }
}