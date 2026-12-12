
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseContentPartBufferAppendEventType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferAppend,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseContentPartBufferAppendEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseContentPartBufferAppendEventType value)
        {
            return value switch
            {
                ResponseContentPartBufferAppendEventType.ContentPartBufferAppend => "content_part_buffer.append",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseContentPartBufferAppendEventType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.append" => ResponseContentPartBufferAppendEventType.ContentPartBufferAppend,
                _ => null,
            };
        }
    }
}