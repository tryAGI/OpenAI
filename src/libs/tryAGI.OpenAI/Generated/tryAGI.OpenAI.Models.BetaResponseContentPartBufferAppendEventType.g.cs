
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaResponseContentPartBufferAppendEventType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferAppend,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaResponseContentPartBufferAppendEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaResponseContentPartBufferAppendEventType value)
        {
            return value switch
            {
                BetaResponseContentPartBufferAppendEventType.ContentPartBufferAppend => "content_part_buffer.append",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaResponseContentPartBufferAppendEventType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.append" => BetaResponseContentPartBufferAppendEventType.ContentPartBufferAppend,
                _ => null,
            };
        }
    }
}