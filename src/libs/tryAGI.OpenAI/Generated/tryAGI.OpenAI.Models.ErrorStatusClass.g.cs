
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ErrorStatusClass
    {
        /// <summary>
        ///
        /// </summary>
        x4xx,
        /// <summary>
        ///
        /// </summary>
        x5xx,
        /// <summary>
        ///
        /// </summary>
        All,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ErrorStatusClassExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ErrorStatusClass value)
        {
            return value switch
            {
                ErrorStatusClass.x4xx => "4xx",
                ErrorStatusClass.x5xx => "5xx",
                ErrorStatusClass.All => "all",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ErrorStatusClass? ToEnum(string value)
        {
            return value switch
            {
                "4xx" => ErrorStatusClass.x4xx,
                "5xx" => ErrorStatusClass.x5xx,
                "all" => ErrorStatusClass.All,
                _ => null,
            };
        }
    }
}