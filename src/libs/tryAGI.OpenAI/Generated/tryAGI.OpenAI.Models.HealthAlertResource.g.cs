
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class HealthAlertResource
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.HealthAlertObjectJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.HealthAlertObject Object { get; set; }

        /// <summary>
        /// Initial notification persistence, in Unix seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.TransitionTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.TransitionType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alert_rule_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AlertRuleId { get; set; }

        /// <summary>
        /// Evaluated transition time, in Unix seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("occurred_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int OccurredAt { get; set; }

        /// <summary>
        /// Present only on legacy notifications.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("group_by")]
        public global::System.Collections.Generic.IList<string>? GroupBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dimensions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.AlertDimensions Dimensions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("window")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.AlertWindow Window { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("measurement")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.MeasurementJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.Measurement Measurement { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="HealthAlertResource" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="object"></param>
        /// <param name="createdAt">
        /// Initial notification persistence, in Unix seconds.
        /// </param>
        /// <param name="type"></param>
        /// <param name="alertRuleId"></param>
        /// <param name="occurredAt">
        /// Evaluated transition time, in Unix seconds.
        /// </param>
        /// <param name="dimensions"></param>
        /// <param name="window"></param>
        /// <param name="measurement"></param>
        /// <param name="groupBy">
        /// Present only on legacy notifications.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public HealthAlertResource(
            string id,
            global::tryAGI.OpenAI.HealthAlertObject @object,
            int createdAt,
            global::tryAGI.OpenAI.TransitionType type,
            string alertRuleId,
            int occurredAt,
            global::tryAGI.OpenAI.AlertDimensions dimensions,
            global::tryAGI.OpenAI.AlertWindow window,
            global::tryAGI.OpenAI.Measurement measurement,
            global::System.Collections.Generic.IList<string>? groupBy)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Object = @object;
            this.CreatedAt = createdAt;
            this.Type = type;
            this.AlertRuleId = alertRuleId ?? throw new global::System.ArgumentNullException(nameof(alertRuleId));
            this.OccurredAt = occurredAt;
            this.GroupBy = groupBy;
            this.Dimensions = dimensions ?? throw new global::System.ArgumentNullException(nameof(dimensions));
            this.Window = window ?? throw new global::System.ArgumentNullException(nameof(window));
            this.Measurement = measurement;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HealthAlertResource" /> class.
        /// </summary>
        public HealthAlertResource()
        {
        }

    }
}