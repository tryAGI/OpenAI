
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: page
    /// </summary>
    public enum MemoryStoreListObject
    {
        /// <summary>
        ///
        /// </summary>
        Page,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MemoryStoreListObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MemoryStoreListObject value)
        {
            return value switch
            {
                MemoryStoreListObject.Page => "page",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MemoryStoreListObject? ToEnum(string value)
        {
            return value switch
            {
                "page" => MemoryStoreListObject.Page,
                _ => null,
            };
        }
    }
}