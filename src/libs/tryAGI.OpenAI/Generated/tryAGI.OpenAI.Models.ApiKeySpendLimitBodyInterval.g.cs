
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The time interval for evaluating spend against the threshold. Currently, only `month` is supported.<br/>
    /// Default Value: month
    /// </summary>
    public enum ApiKeySpendLimitBodyInterval
    {
        /// <summary>
        ///
        /// </summary>
        Month,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ApiKeySpendLimitBodyIntervalExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApiKeySpendLimitBodyInterval value)
        {
            return value switch
            {
                ApiKeySpendLimitBodyInterval.Month => "month",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApiKeySpendLimitBodyInterval? ToEnum(string value)
        {
            return value switch
            {
                "month" => ApiKeySpendLimitBodyInterval.Month,
                _ => null,
            };
        }
    }
}