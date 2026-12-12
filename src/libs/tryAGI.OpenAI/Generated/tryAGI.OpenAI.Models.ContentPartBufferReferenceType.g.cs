
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ContentPartBufferReferenceType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferReference,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ContentPartBufferReferenceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ContentPartBufferReferenceType value)
        {
            return value switch
            {
                ContentPartBufferReferenceType.ContentPartBufferReference => "content_part_buffer_reference",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ContentPartBufferReferenceType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer_reference" => ContentPartBufferReferenceType.ContentPartBufferReference,
                _ => null,
            };
        }
    }
}