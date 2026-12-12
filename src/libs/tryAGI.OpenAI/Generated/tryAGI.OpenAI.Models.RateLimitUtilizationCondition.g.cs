
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RateLimitUtilizationCondition
    {
        /// <summary>
        /// Default Value: rate_limit_utilization
        /// </summary>
        /// <default>global::tryAGI.OpenAI.RateLimitUtilizationConditionType.RateLimitUtilization</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.RateLimitUtilizationConditionTypeJsonConverter))]
        public global::tryAGI.OpenAI.RateLimitUtilizationConditionType Type { get; set; } = global::tryAGI.OpenAI.RateLimitUtilizationConditionType.RateLimitUtilization;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Threshold { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metric")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.RateLimitMetric1JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.RateLimitMetric1 Metric { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("consecutive_minutes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ConsecutiveMinutes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RateLimitUtilizationCondition" /> class.
        /// </summary>
        /// <param name="threshold"></param>
        /// <param name="metric"></param>
        /// <param name="consecutiveMinutes"></param>
        /// <param name="type">
        /// Default Value: rate_limit_utilization
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RateLimitUtilizationCondition(
            double threshold,
            global::tryAGI.OpenAI.RateLimitMetric1 metric,
            int consecutiveMinutes,
            global::tryAGI.OpenAI.RateLimitUtilizationConditionType type = global::tryAGI.OpenAI.RateLimitUtilizationConditionType.RateLimitUtilization)
        {
            this.Type = type;
            this.Threshold = threshold;
            this.Metric = metric;
            this.ConsecutiveMinutes = consecutiveMinutes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RateLimitUtilizationCondition" /> class.
        /// </summary>
        public RateLimitUtilizationCondition()
        {
        }

    }
}