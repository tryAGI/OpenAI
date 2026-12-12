
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseContentPartBufferAppendedEventType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferAppended,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseContentPartBufferAppendedEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseContentPartBufferAppendedEventType value)
        {
            return value switch
            {
                ResponseContentPartBufferAppendedEventType.ContentPartBufferAppended => "content_part_buffer.appended",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseContentPartBufferAppendedEventType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.appended" => ResponseContentPartBufferAppendedEventType.ContentPartBufferAppended,
                _ => null,
            };
        }
    }
}