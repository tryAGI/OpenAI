
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RateLimitUtilizationMeasurement
    {
        /// <summary>
        /// Default Value: rate_limit_utilization
        /// </summary>
        /// <default>global::tryAGI.OpenAI.RateLimitUtilizationMeasurementType.RateLimitUtilization</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.RateLimitUtilizationMeasurementTypeJsonConverter))]
        public global::tryAGI.OpenAI.RateLimitUtilizationMeasurementType Type { get; set; } = global::tryAGI.OpenAI.RateLimitUtilizationMeasurementType.RateLimitUtilization;

        /// <summary>
        /// Peak utilization of the enforced bucket in the evaluated minute.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Value { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.RateLimitMetricJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.RateLimitMetric Metric { get; set; }

        /// <summary>
        /// Enforced quota scope, which can be shared by multiple models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rate_limit_scope")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RateLimitScope { get; set; }

        /// <summary>
        /// Configured consecutive breaching minutes required to trigger.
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
        /// Initializes a new instance of the <see cref="RateLimitUtilizationMeasurement" /> class.
        /// </summary>
        /// <param name="value">
        /// Peak utilization of the enforced bucket in the evaluated minute.
        /// </param>
        /// <param name="threshold"></param>
        /// <param name="metric"></param>
        /// <param name="rateLimitScope">
        /// Enforced quota scope, which can be shared by multiple models.
        /// </param>
        /// <param name="consecutiveMinutes">
        /// Configured consecutive breaching minutes required to trigger.
        /// </param>
        /// <param name="type">
        /// Default Value: rate_limit_utilization
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RateLimitUtilizationMeasurement(
            double value,
            double threshold,
            global::tryAGI.OpenAI.RateLimitMetric metric,
            string rateLimitScope,
            int consecutiveMinutes,
            global::tryAGI.OpenAI.RateLimitUtilizationMeasurementType type = global::tryAGI.OpenAI.RateLimitUtilizationMeasurementType.RateLimitUtilization)
        {
            this.Type = type;
            this.Value = value;
            this.Threshold = threshold;
            this.Metric = metric;
            this.RateLimitScope = rateLimitScope ?? throw new global::System.ArgumentNullException(nameof(rateLimitScope));
            this.ConsecutiveMinutes = consecutiveMinutes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RateLimitUtilizationMeasurement" /> class.
        /// </summary>
        public RateLimitUtilizationMeasurement()
        {
        }

    }
}