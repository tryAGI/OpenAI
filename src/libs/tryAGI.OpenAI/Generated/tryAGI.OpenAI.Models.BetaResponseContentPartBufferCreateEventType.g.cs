
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaResponseContentPartBufferCreateEventType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferCreate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaResponseContentPartBufferCreateEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaResponseContentPartBufferCreateEventType value)
        {
            return value switch
            {
                BetaResponseContentPartBufferCreateEventType.ContentPartBufferCreate => "content_part_buffer.create",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaResponseContentPartBufferCreateEventType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.create" => BetaResponseContentPartBufferCreateEventType.ContentPartBufferCreate,
                _ => null,
            };
        }
    }
}