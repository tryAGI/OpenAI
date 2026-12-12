
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseContentPartBufferDeletedEventType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferDeleted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseContentPartBufferDeletedEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseContentPartBufferDeletedEventType value)
        {
            return value switch
            {
                ResponseContentPartBufferDeletedEventType.ContentPartBufferDeleted => "content_part_buffer.deleted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseContentPartBufferDeletedEventType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.deleted" => ResponseContentPartBufferDeletedEventType.ContentPartBufferDeleted,
                _ => null,
            };
        }
    }
}