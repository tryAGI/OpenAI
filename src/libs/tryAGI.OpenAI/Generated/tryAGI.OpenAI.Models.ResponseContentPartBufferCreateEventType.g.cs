
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseContentPartBufferCreateEventType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferCreate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseContentPartBufferCreateEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseContentPartBufferCreateEventType value)
        {
            return value switch
            {
                ResponseContentPartBufferCreateEventType.ContentPartBufferCreate => "content_part_buffer.create",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseContentPartBufferCreateEventType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.create" => ResponseContentPartBufferCreateEventType.ContentPartBufferCreate,
                _ => null,
            };
        }
    }
}