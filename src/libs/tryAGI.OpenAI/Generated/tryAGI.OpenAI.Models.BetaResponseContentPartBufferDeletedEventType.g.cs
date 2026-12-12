
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaResponseContentPartBufferDeletedEventType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferDeleted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaResponseContentPartBufferDeletedEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaResponseContentPartBufferDeletedEventType value)
        {
            return value switch
            {
                BetaResponseContentPartBufferDeletedEventType.ContentPartBufferDeleted => "content_part_buffer.deleted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaResponseContentPartBufferDeletedEventType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.deleted" => BetaResponseContentPartBufferDeletedEventType.ContentPartBufferDeleted,
                _ => null,
            };
        }
    }
}