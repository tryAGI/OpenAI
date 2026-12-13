
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: completed
    /// </summary>
    public enum ResponseVideoReadCallOutputStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseVideoReadCallOutputStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseVideoReadCallOutputStatus value)
        {
            return value switch
            {
                ResponseVideoReadCallOutputStatus.Completed => "completed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseVideoReadCallOutputStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => ResponseVideoReadCallOutputStatus.Completed,
                _ => null,
            };
        }
    }
}