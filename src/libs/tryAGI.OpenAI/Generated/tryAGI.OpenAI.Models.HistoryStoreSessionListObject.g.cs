
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: page
    /// </summary>
    public enum HistoryStoreSessionListObject
    {
        /// <summary>
        ///
        /// </summary>
        Page,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class HistoryStoreSessionListObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this HistoryStoreSessionListObject value)
        {
            return value switch
            {
                HistoryStoreSessionListObject.Page => "page",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static HistoryStoreSessionListObject? ToEnum(string value)
        {
            return value switch
            {
                "page" => HistoryStoreSessionListObject.Page,
                _ => null,
            };
        }
    }
}