
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaResponseContentPartBufferAppendedEventType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferAppended,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaResponseContentPartBufferAppendedEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaResponseContentPartBufferAppendedEventType value)
        {
            return value switch
            {
                BetaResponseContentPartBufferAppendedEventType.ContentPartBufferAppended => "content_part_buffer.appended",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaResponseContentPartBufferAppendedEventType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.appended" => BetaResponseContentPartBufferAppendedEventType.ContentPartBufferAppended,
                _ => null,
            };
        }
    }
}