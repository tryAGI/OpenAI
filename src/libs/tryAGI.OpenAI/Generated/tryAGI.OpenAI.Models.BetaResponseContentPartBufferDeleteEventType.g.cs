
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaResponseContentPartBufferDeleteEventType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferDelete,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaResponseContentPartBufferDeleteEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaResponseContentPartBufferDeleteEventType value)
        {
            return value switch
            {
                BetaResponseContentPartBufferDeleteEventType.ContentPartBufferDelete => "content_part_buffer.delete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaResponseContentPartBufferDeleteEventType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.delete" => BetaResponseContentPartBufferDeleteEventType.ContentPartBufferDelete,
                _ => null,
            };
        }
    }
}