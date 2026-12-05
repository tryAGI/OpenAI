
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ReportedCompletionWindow
    {
        /// <summary>
        ///
        /// </summary>
        x2h,
        /// <summary>
        ///
        /// </summary>
        x8h,
        /// <summary>
        ///
        /// </summary>
        Unlabeled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ReportedCompletionWindowExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReportedCompletionWindow value)
        {
            return value switch
            {
                ReportedCompletionWindow.x2h => "2h",
                ReportedCompletionWindow.x8h => "8h",
                ReportedCompletionWindow.Unlabeled => "unlabeled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReportedCompletionWindow? ToEnum(string value)
        {
            return value switch
            {
                "2h" => ReportedCompletionWindow.x2h,
                "8h" => ReportedCompletionWindow.x8h,
                "unlabeled" => ReportedCompletionWindow.Unlabeled,
                _ => null,
            };
        }
    }
}