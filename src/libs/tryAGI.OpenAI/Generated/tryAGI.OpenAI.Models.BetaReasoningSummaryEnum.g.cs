
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaReasoningSummaryEnum
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Concise,
        /// <summary>
        ///
        /// </summary>
        Detailed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaReasoningSummaryEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaReasoningSummaryEnum value)
        {
            return value switch
            {
                BetaReasoningSummaryEnum.Auto => "auto",
                BetaReasoningSummaryEnum.Concise => "concise",
                BetaReasoningSummaryEnum.Detailed => "detailed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaReasoningSummaryEnum? ToEnum(string value)
        {
            return value switch
            {
                "auto" => BetaReasoningSummaryEnum.Auto,
                "concise" => BetaReasoningSummaryEnum.Concise,
                "detailed" => BetaReasoningSummaryEnum.Detailed,
                _ => null,
            };
        }
    }
}