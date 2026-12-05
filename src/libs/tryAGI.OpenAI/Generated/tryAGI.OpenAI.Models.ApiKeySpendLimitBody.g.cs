
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Represents a hard spend limit configured for a project API key.
    /// </summary>
    public sealed partial class ApiKeySpendLimitBody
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
        /// <default>global::tryAGI.OpenAI.ApiKeySpendLimitBodyCurrency.Usd</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("currency")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ApiKeySpendLimitBodyCurrencyJsonConverter))]
        public global::tryAGI.OpenAI.ApiKeySpendLimitBodyCurrency Currency { get; set; } = global::tryAGI.OpenAI.ApiKeySpendLimitBodyCurrency.Usd;

        /// <summary>
        /// The time interval for evaluating spend against the threshold. Currently, only `month` is supported.<br/>
        /// Default Value: month
        /// </summary>
        /// <default>global::tryAGI.OpenAI.ApiKeySpendLimitBodyInterval.Month</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("interval")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ApiKeySpendLimitBodyIntervalJsonConverter))]
        public global::tryAGI.OpenAI.ApiKeySpendLimitBodyInterval Interval { get; set; } = global::tryAGI.OpenAI.ApiKeySpendLimitBodyInterval.Month;

        /// <summary>
        /// The current enforcement state of the hard spend limit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforcement")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ApiKeySpendLimitEnforcementBody Enforcement { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeySpendLimitBody" /> class.
        /// </summary>
        /// <param name="thresholdAmount">
        /// The monthly hard spend limit amount, in USD cents.
        /// </param>
        /// <param name="enforcement">
        /// The current enforcement state of the hard spend limit.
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
        public ApiKeySpendLimitBody(
            int thresholdAmount,
            global::tryAGI.OpenAI.ApiKeySpendLimitEnforcementBody enforcement,
            global::tryAGI.OpenAI.ApiKeySpendLimitBodyCurrency currency = global::tryAGI.OpenAI.ApiKeySpendLimitBodyCurrency.Usd,
            global::tryAGI.OpenAI.ApiKeySpendLimitBodyInterval interval = global::tryAGI.OpenAI.ApiKeySpendLimitBodyInterval.Month)
        {
            this.ThresholdAmount = thresholdAmount;
            this.Currency = currency;
            this.Interval = interval;
            this.Enforcement = enforcement ?? throw new global::System.ArgumentNullException(nameof(enforcement));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeySpendLimitBody" /> class.
        /// </summary>
        public ApiKeySpendLimitBody()
        {
        }

    }
}