
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseContentPartBufferCreatedEventType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferCreated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseContentPartBufferCreatedEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseContentPartBufferCreatedEventType value)
        {
            return value switch
            {
                ResponseContentPartBufferCreatedEventType.ContentPartBufferCreated => "content_part_buffer.created",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseContentPartBufferCreatedEventType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.created" => ResponseContentPartBufferCreatedEventType.ContentPartBufferCreated,
                _ => null,
            };
        }
    }
}