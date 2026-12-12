
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PromptCacheHitRateMeasurement
    {
        /// <summary>
        /// Default Value: prompt_cache_hit_rate
        /// </summary>
        /// <default>global::tryAGI.OpenAI.PromptCacheHitRateMeasurementType.PromptCacheHitRate</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.PromptCacheHitRateMeasurementTypeJsonConverter))]
        public global::tryAGI.OpenAI.PromptCacheHitRateMeasurementType Type { get; set; } = global::tryAGI.OpenAI.PromptCacheHitRateMeasurementType.PromptCacheHitRate;

        /// <summary>
        ///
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
        [global::System.Text.Json.Serialization.JsonPropertyName("input_token_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InputTokenCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cached_input_token_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CachedInputTokenCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptCacheHitRateMeasurement" /> class.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="threshold"></param>
        /// <param name="inputTokenCount"></param>
        /// <param name="cachedInputTokenCount"></param>
        /// <param name="type">
        /// Default Value: prompt_cache_hit_rate
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PromptCacheHitRateMeasurement(
            double value,
            double threshold,
            int inputTokenCount,
            int cachedInputTokenCount,
            global::tryAGI.OpenAI.PromptCacheHitRateMeasurementType type = global::tryAGI.OpenAI.PromptCacheHitRateMeasurementType.PromptCacheHitRate)
        {
            this.Type = type;
            this.Value = value;
            this.Threshold = threshold;
            this.InputTokenCount = inputTokenCount;
            this.CachedInputTokenCount = cachedInputTokenCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptCacheHitRateMeasurement" /> class.
        /// </summary>
        public PromptCacheHitRateMeasurement()
        {
        }

    }
}