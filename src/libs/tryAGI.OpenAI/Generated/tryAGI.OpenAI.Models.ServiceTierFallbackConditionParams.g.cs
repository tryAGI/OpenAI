
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ServiceTierFallbackConditionParams
    {
        /// <summary>
        /// Default Value: service_tier_fallback_rate
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ServiceTierFallbackConditionParamsType.ServiceTierFallbackRate</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ServiceTierFallbackConditionParamsTypeJsonConverter))]
        public global::tryAGI.OpenAI.ServiceTierFallbackConditionParamsType Type { get; set; } = global::tryAGI.OpenAI.ServiceTierFallbackConditionParamsType.ServiceTierFallbackRate;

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
        public global::tryAGI.OpenAI.SourceTier? SourceTier { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceTierFallbackConditionParams" /> class.
        /// </summary>
        /// <param name="threshold"></param>
        /// <param name="sourceTier"></param>
        /// <param name="type">
        /// Default Value: service_tier_fallback_rate
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceTierFallbackConditionParams(
            double threshold,
            global::tryAGI.OpenAI.SourceTier? sourceTier,
            global::tryAGI.OpenAI.ServiceTierFallbackConditionParamsType type = global::tryAGI.OpenAI.ServiceTierFallbackConditionParamsType.ServiceTierFallbackRate)
        {
            this.Type = type;
            this.Threshold = threshold;
            this.SourceTier = sourceTier;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceTierFallbackConditionParams" /> class.
        /// </summary>
        public ServiceTierFallbackConditionParams()
        {
        }

        /// <summary>
        /// Creates a new <see cref="ServiceTierFallbackConditionParams"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static ServiceTierFallbackConditionParams FromThreshold(double threshold)
        {
            return new ServiceTierFallbackConditionParams
            {
                Threshold = threshold,
            };
        }

    }
}