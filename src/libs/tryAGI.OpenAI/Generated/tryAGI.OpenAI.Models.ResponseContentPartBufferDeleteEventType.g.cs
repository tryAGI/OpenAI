
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseContentPartBufferDeleteEventType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferDelete,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseContentPartBufferDeleteEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseContentPartBufferDeleteEventType value)
        {
            return value switch
            {
                ResponseContentPartBufferDeleteEventType.ContentPartBufferDelete => "content_part_buffer.delete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseContentPartBufferDeleteEventType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.delete" => ResponseContentPartBufferDeleteEventType.ContentPartBufferDelete,
                _ => null,
            };
        }
    }
}