
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ServiceTierFallbackRateMeasurement
    {
        /// <summary>
        /// Default Value: service_tier_fallback_rate
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurementType.ServiceTierFallbackRate</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ServiceTierFallbackRateMeasurementTypeJsonConverter))]
        public global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurementType Type { get; set; } = global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurementType.ServiceTierFallbackRate;

        /// <summary>
        /// Fallback count divided by eligible attempt count.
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
        /// Effective requested service tier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_tier")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.FallbackSourceTierJsonConverter))]
        public global::tryAGI.OpenAI.FallbackSourceTier SourceTier { get; set; }

        /// <summary>
        /// Eligible routing attempts in the evaluated window.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eligible_attempt_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int EligibleAttemptCount { get; set; }

        /// <summary>
        /// Eligible attempts downgraded to standard due to capacity.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fallback_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int FallbackCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceTierFallbackRateMeasurement" /> class.
        /// </summary>
        /// <param name="value">
        /// Fallback count divided by eligible attempt count.
        /// </param>
        /// <param name="threshold"></param>
        /// <param name="eligibleAttemptCount">
        /// Eligible routing attempts in the evaluated window.
        /// </param>
        /// <param name="fallbackCount">
        /// Eligible attempts downgraded to standard due to capacity.
        /// </param>
        /// <param name="sourceTier">
        /// Effective requested service tier.
        /// </param>
        /// <param name="type">
        /// Default Value: service_tier_fallback_rate
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceTierFallbackRateMeasurement(
            double value,
            double threshold,
            int eligibleAttemptCount,
            int fallbackCount,
            global::tryAGI.OpenAI.FallbackSourceTier sourceTier,
            global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurementType type = global::tryAGI.OpenAI.ServiceTierFallbackRateMeasurementType.ServiceTierFallbackRate)
        {
            this.Type = type;
            this.Value = value;
            this.Threshold = threshold;
            this.SourceTier = sourceTier;
            this.EligibleAttemptCount = eligibleAttemptCount;
            this.FallbackCount = fallbackCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceTierFallbackRateMeasurement" /> class.
        /// </summary>
        public ServiceTierFallbackRateMeasurement()
        {
        }

    }
}