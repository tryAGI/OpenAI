
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateHealthAlertRuleBody
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("condition")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.Condition2JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.Condition2 Condition { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filters")]
        public global::tryAGI.OpenAI.AlertRuleFiltersParams? Filters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("notifications")]
        public global::tryAGI.OpenAI.AlertRuleNotificationsParams? Notifications { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateHealthAlertRuleBody" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="condition"></param>
        /// <param name="enabled"></param>
        /// <param name="filters"></param>
        /// <param name="notifications"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateHealthAlertRuleBody(
            string name,
            global::tryAGI.OpenAI.Condition2 condition,
            bool? enabled,
            global::tryAGI.OpenAI.AlertRuleFiltersParams? filters,
            global::tryAGI.OpenAI.AlertRuleNotificationsParams? notifications)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Condition = condition;
            this.Enabled = enabled;
            this.Filters = filters;
            this.Notifications = notifications;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateHealthAlertRuleBody" /> class.
        /// </summary>
        public CreateHealthAlertRuleBody()
        {
        }

    }
}