
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ErrorRateConditionParams
    {
        /// <summary>
        /// Default Value: error_rate
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ErrorRateConditionParamsType.ErrorRate</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ErrorRateConditionParamsTypeJsonConverter))]
        public global::tryAGI.OpenAI.ErrorRateConditionParamsType Type { get; set; } = global::tryAGI.OpenAI.ErrorRateConditionParamsType.ErrorRate;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Threshold { get; set; }

        /// <summary>
        /// Evaluation window in seconds. Must be 300, 900, or 1800 (5, 15, or 30 minutes).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("window_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int WindowSeconds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_class")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ErrorStatusClassJsonConverter))]
        public global::tryAGI.OpenAI.ErrorStatusClass? StatusClass { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_codes")]
        public global::System.Collections.Generic.IList<int>? StatusCodes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorRateConditionParams" /> class.
        /// </summary>
        /// <param name="threshold"></param>
        /// <param name="windowSeconds">
        /// Evaluation window in seconds. Must be 300, 900, or 1800 (5, 15, or 30 minutes).
        /// </param>
        /// <param name="statusClass"></param>
        /// <param name="statusCodes"></param>
        /// <param name="type">
        /// Default Value: error_rate
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ErrorRateConditionParams(
            double threshold,
            int windowSeconds,
            global::tryAGI.OpenAI.ErrorStatusClass? statusClass,
            global::System.Collections.Generic.IList<int>? statusCodes,
            global::tryAGI.OpenAI.ErrorRateConditionParamsType type = global::tryAGI.OpenAI.ErrorRateConditionParamsType.ErrorRate)
        {
            this.Type = type;
            this.Threshold = threshold;
            this.WindowSeconds = windowSeconds;
            this.StatusClass = statusClass;
            this.StatusCodes = statusCodes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorRateConditionParams" /> class.
        /// </summary>
        public ErrorRateConditionParams()
        {
        }

    }
}