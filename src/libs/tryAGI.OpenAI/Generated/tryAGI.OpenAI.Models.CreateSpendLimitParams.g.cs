
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The monthly hard spend limit to set on the API key.
    /// </summary>
    public sealed partial class CreateSpendLimitParams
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
        /// <default>global::tryAGI.OpenAI.CreateSpendLimitParamsCurrency.Usd</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("currency")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.CreateSpendLimitParamsCurrencyJsonConverter))]
        public global::tryAGI.OpenAI.CreateSpendLimitParamsCurrency Currency { get; set; } = global::tryAGI.OpenAI.CreateSpendLimitParamsCurrency.Usd;

        /// <summary>
        /// The time interval for evaluating spend against the threshold. Currently, only `month` is supported.<br/>
        /// Default Value: month
        /// </summary>
        /// <default>global::tryAGI.OpenAI.CreateSpendLimitParamsInterval.Month</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("interval")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.CreateSpendLimitParamsIntervalJsonConverter))]
        public global::tryAGI.OpenAI.CreateSpendLimitParamsInterval Interval { get; set; } = global::tryAGI.OpenAI.CreateSpendLimitParamsInterval.Month;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSpendLimitParams" /> class.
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
        public CreateSpendLimitParams(
            int thresholdAmount,
            global::tryAGI.OpenAI.CreateSpendLimitParamsCurrency currency = global::tryAGI.OpenAI.CreateSpendLimitParamsCurrency.Usd,
            global::tryAGI.OpenAI.CreateSpendLimitParamsInterval interval = global::tryAGI.OpenAI.CreateSpendLimitParamsInterval.Month)
        {
            this.ThresholdAmount = thresholdAmount;
            this.Currency = currency;
            this.Interval = interval;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSpendLimitParams" /> class.
        /// </summary>
        public CreateSpendLimitParams()
        {
        }

        /// <summary>
        /// Creates a new <see cref="CreateSpendLimitParams"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static CreateSpendLimitParams FromThresholdAmount(int thresholdAmount)
        {
            return new CreateSpendLimitParams
            {
                ThresholdAmount = thresholdAmount,
            };
        }

    }
}