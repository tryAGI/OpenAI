
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ReasoningSummaryEnum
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
    public static class ReasoningSummaryEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReasoningSummaryEnum value)
        {
            return value switch
            {
                ReasoningSummaryEnum.Auto => "auto",
                ReasoningSummaryEnum.Concise => "concise",
                ReasoningSummaryEnum.Detailed => "detailed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReasoningSummaryEnum? ToEnum(string value)
        {
            return value switch
            {
                "auto" => ReasoningSummaryEnum.Auto,
                "concise" => ReasoningSummaryEnum.Concise,
                "detailed" => ReasoningSummaryEnum.Detailed,
                _ => null,
            };
        }
    }
}