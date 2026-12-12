
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PromptCacheHitRateConditionParams
    {
        /// <summary>
        /// Default Value: prompt_cache_hit_rate
        /// </summary>
        /// <default>global::tryAGI.OpenAI.PromptCacheHitRateConditionParamsType.PromptCacheHitRate</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.PromptCacheHitRateConditionParamsTypeJsonConverter))]
        public global::tryAGI.OpenAI.PromptCacheHitRateConditionParamsType Type { get; set; } = global::tryAGI.OpenAI.PromptCacheHitRateConditionParamsType.PromptCacheHitRate;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Threshold { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptCacheHitRateConditionParams" /> class.
        /// </summary>
        /// <param name="threshold"></param>
        /// <param name="type">
        /// Default Value: prompt_cache_hit_rate
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PromptCacheHitRateConditionParams(
            double threshold,
            global::tryAGI.OpenAI.PromptCacheHitRateConditionParamsType type = global::tryAGI.OpenAI.PromptCacheHitRateConditionParamsType.PromptCacheHitRate)
        {
            this.Type = type;
            this.Threshold = threshold;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptCacheHitRateConditionParams" /> class.
        /// </summary>
        public PromptCacheHitRateConditionParams()
        {
        }

        /// <summary>
        /// Creates a new <see cref="PromptCacheHitRateConditionParams"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static PromptCacheHitRateConditionParams FromThreshold(double threshold)
        {
            return new PromptCacheHitRateConditionParams
            {
                Threshold = threshold,
            };
        }

    }
}