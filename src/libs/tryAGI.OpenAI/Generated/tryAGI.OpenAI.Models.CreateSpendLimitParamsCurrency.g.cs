
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The currency for the threshold amount. Currently, only `USD` is supported.<br/>
    /// Default Value: USD
    /// </summary>
    public enum CreateSpendLimitParamsCurrency
    {
        /// <summary>
        ///
        /// </summary>
        Usd,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateSpendLimitParamsCurrencyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpendLimitParamsCurrency value)
        {
            return value switch
            {
                CreateSpendLimitParamsCurrency.Usd => "USD",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpendLimitParamsCurrency? ToEnum(string value)
        {
            return value switch
            {
                "USD" => CreateSpendLimitParamsCurrency.Usd,
                _ => null,
            };
        }
    }
}