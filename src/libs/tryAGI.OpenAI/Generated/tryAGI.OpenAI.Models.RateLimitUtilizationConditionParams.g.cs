
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RateLimitUtilizationConditionParams
    {
        /// <summary>
        /// Default Value: rate_limit_utilization
        /// </summary>
        /// <default>global::tryAGI.OpenAI.RateLimitUtilizationConditionParamsType.RateLimitUtilization</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.RateLimitUtilizationConditionParamsTypeJsonConverter))]
        public global::tryAGI.OpenAI.RateLimitUtilizationConditionParamsType Type { get; set; } = global::tryAGI.OpenAI.RateLimitUtilizationConditionParamsType.RateLimitUtilization;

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
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold")]
        public double? Threshold { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("consecutive_minutes")]
        public int? ConsecutiveMinutes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RateLimitUtilizationConditionParams" /> class.
        /// </summary>
        /// <param name="metric"></param>
        /// <param name="threshold"></param>
        /// <param name="consecutiveMinutes"></param>
        /// <param name="type">
        /// Default Value: rate_limit_utilization
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RateLimitUtilizationConditionParams(
            global::tryAGI.OpenAI.RateLimitMetric1 metric,
            double? threshold,
            int? consecutiveMinutes,
            global::tryAGI.OpenAI.RateLimitUtilizationConditionParamsType type = global::tryAGI.OpenAI.RateLimitUtilizationConditionParamsType.RateLimitUtilization)
        {
            this.Type = type;
            this.Metric = metric;
            this.Threshold = threshold;
            this.ConsecutiveMinutes = consecutiveMinutes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RateLimitUtilizationConditionParams" /> class.
        /// </summary>
        public RateLimitUtilizationConditionParams()
        {
        }

        /// <summary>
        /// Creates a new <see cref="RateLimitUtilizationConditionParams"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static RateLimitUtilizationConditionParams FromMetric(global::tryAGI.OpenAI.RateLimitMetric1 metric)
        {
            return new RateLimitUtilizationConditionParams
            {
                Metric = metric,
            };
        }

    }
}