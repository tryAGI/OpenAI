
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ServiceTierFallbackCondition
    {
        /// <summary>
        /// Default Value: service_tier_fallback_rate
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ServiceTierFallbackConditionType.ServiceTierFallbackRate</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ServiceTierFallbackConditionTypeJsonConverter))]
        public global::tryAGI.OpenAI.ServiceTierFallbackConditionType Type { get; set; } = global::tryAGI.OpenAI.ServiceTierFallbackConditionType.ServiceTierFallbackRate;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Threshold { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_tier")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.SourceTierJsonConverter))]
        public global::tryAGI.OpenAI.SourceTier SourceTier { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceTierFallbackCondition" /> class.
        /// </summary>
        /// <param name="threshold"></param>
        /// <param name="sourceTier"></param>
        /// <param name="type">
        /// Default Value: service_tier_fallback_rate
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceTierFallbackCondition(
            double threshold,
            global::tryAGI.OpenAI.SourceTier sourceTier,
            global::tryAGI.OpenAI.ServiceTierFallbackConditionType type = global::tryAGI.OpenAI.ServiceTierFallbackConditionType.ServiceTierFallbackRate)
        {
            this.Type = type;
            this.Threshold = threshold;
            this.SourceTier = sourceTier;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceTierFallbackCondition" /> class.
        /// </summary>
        public ServiceTierFallbackCondition()
        {
        }

        /// <summary>
        /// Creates a new <see cref="ServiceTierFallbackCondition"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static ServiceTierFallbackCondition FromThreshold(double threshold)
        {
            return new ServiceTierFallbackCondition
            {
                Threshold = threshold,
            };
        }

    }
}