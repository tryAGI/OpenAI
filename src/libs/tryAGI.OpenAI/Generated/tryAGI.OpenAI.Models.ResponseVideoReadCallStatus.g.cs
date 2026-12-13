
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseVideoReadCallStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        Incomplete,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseVideoReadCallStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseVideoReadCallStatus value)
        {
            return value switch
            {
                ResponseVideoReadCallStatus.Completed => "completed",
                ResponseVideoReadCallStatus.InProgress => "in_progress",
                ResponseVideoReadCallStatus.Incomplete => "incomplete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseVideoReadCallStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => ResponseVideoReadCallStatus.Completed,
                "in_progress" => ResponseVideoReadCallStatus.InProgress,
                "incomplete" => ResponseVideoReadCallStatus.Incomplete,
                _ => null,
            };
        }
    }
}