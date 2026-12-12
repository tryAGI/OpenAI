
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The currency for the threshold amount. Currently, only `USD` is supported.<br/>
    /// Default Value: USD
    /// </summary>
    public enum ApiKeySpendLimitBodyCurrency
    {
        /// <summary>
        ///
        /// </summary>
        Usd,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ApiKeySpendLimitBodyCurrencyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApiKeySpendLimitBodyCurrency value)
        {
            return value switch
            {
                ApiKeySpendLimitBodyCurrency.Usd => "USD",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApiKeySpendLimitBodyCurrency? ToEnum(string value)
        {
            return value switch
            {
                "USD" => ApiKeySpendLimitBodyCurrency.Usd,
                _ => null,
            };
        }
    }
}