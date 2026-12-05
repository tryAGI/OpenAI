
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: page
    /// </summary>
    public enum HistoryStoreListObject
    {
        /// <summary>
        ///
        /// </summary>
        Page,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class HistoryStoreListObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this HistoryStoreListObject value)
        {
            return value switch
            {
                HistoryStoreListObject.Page => "page",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static HistoryStoreListObject? ToEnum(string value)
        {
            return value switch
            {
                "page" => HistoryStoreListObject.Page,
                _ => null,
            };
        }
    }
}