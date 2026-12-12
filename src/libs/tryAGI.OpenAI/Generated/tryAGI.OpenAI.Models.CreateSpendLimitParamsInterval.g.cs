
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The time interval for evaluating spend against the threshold. Currently, only `month` is supported.<br/>
    /// Default Value: month
    /// </summary>
    public enum CreateSpendLimitParamsInterval
    {
        /// <summary>
        ///
        /// </summary>
        Month,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateSpendLimitParamsIntervalExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSpendLimitParamsInterval value)
        {
            return value switch
            {
                CreateSpendLimitParamsInterval.Month => "month",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSpendLimitParamsInterval? ToEnum(string value)
        {
            return value switch
            {
                "month" => CreateSpendLimitParamsInterval.Month,
                _ => null,
            };
        }
    }
}