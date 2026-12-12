
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The monthly hard spend limit for this API key. Set to `null` to remove the limit.
    /// </summary>
    public sealed partial class UpdateProjectKeySpendLimitParams
    {
        /// <summary>
        /// The monthly hard spend limit amount, in USD cents.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold_amount")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ThresholdAmount { get; set; }

        /// <summary>
        /// The currency for the threshold amount. Currently, only `USD` is supported.<br/>
        /// Default Value: USD
        /// </summary>
        /// <default>global::tryAGI.OpenAI.UpdateProjectKeySpendLimitParamsCurrency.Usd</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("currency")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.UpdateProjectKeySpendLimitParamsCurrencyJsonConverter))]
        public global::tryAGI.OpenAI.UpdateProjectKeySpendLimitParamsCurrency Currency { get; set; } = global::tryAGI.OpenAI.UpdateProjectKeySpendLimitParamsCurrency.Usd;

        /// <summary>
        /// The time interval for evaluating spend against the threshold. Currently, only `month` is supported.<br/>
        /// Default Value: month
        /// </summary>
        /// <default>global::tryAGI.OpenAI.UpdateProjectKeySpendLimitParamsInterval.Month</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("interval")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.UpdateProjectKeySpendLimitParamsIntervalJsonConverter))]
        public global::tryAGI.OpenAI.UpdateProjectKeySpendLimitParamsInterval Interval { get; set; } = global::tryAGI.OpenAI.UpdateProjectKeySpendLimitParamsInterval.Month;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectKeySpendLimitParams" /> class.
        /// </summary>
        /// <param name="thresholdAmount">
        /// The monthly hard spend limit amount, in USD cents.
        /// </param>
        /// <param name="currency">
        /// The currency for the threshold amount. Currently, only `USD` is supported.<br/>
        /// Default Value: USD
        /// </param>
        /// <param name="interval">
        /// The time interval for evaluating spend against the threshold. Currently, only `month` is supported.<br/>
        /// Default Value: month
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateProjectKeySpendLimitParams(
            int thresholdAmount,
            global::tryAGI.OpenAI.UpdateProjectKeySpendLimitParamsCurrency currency = global::tryAGI.OpenAI.UpdateProjectKeySpendLimitParamsCurrency.Usd,
            global::tryAGI.OpenAI.UpdateProjectKeySpendLimitParamsInterval interval = global::tryAGI.OpenAI.UpdateProjectKeySpendLimitParamsInterval.Month)
        {
            this.ThresholdAmount = thresholdAmount;
            this.Currency = currency;
            this.Interval = interval;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectKeySpendLimitParams" /> class.
        /// </summary>
        public UpdateProjectKeySpendLimitParams()
        {
        }

        /// <summary>
        /// Creates a new <see cref="UpdateProjectKeySpendLimitParams"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static UpdateProjectKeySpendLimitParams FromThresholdAmount(int thresholdAmount)
        {
            return new UpdateProjectKeySpendLimitParams
            {
                ThresholdAmount = thresholdAmount,
            };
        }

    }
}