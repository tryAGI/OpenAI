
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponsesClientEventDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferAppend,
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferCreate,
        /// <summary>
        ///
        /// </summary>
        ContentPartBufferDelete,
        /// <summary>
        ///
        /// </summary>
        ResponseSteer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponsesClientEventDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponsesClientEventDiscriminatorType value)
        {
            return value switch
            {
                ResponsesClientEventDiscriminatorType.ContentPartBufferAppend => "content_part_buffer.append",
                ResponsesClientEventDiscriminatorType.ContentPartBufferCreate => "content_part_buffer.create",
                ResponsesClientEventDiscriminatorType.ContentPartBufferDelete => "content_part_buffer.delete",
                ResponsesClientEventDiscriminatorType.ResponseSteer => "response.steer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponsesClientEventDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.append" => ResponsesClientEventDiscriminatorType.ContentPartBufferAppend,
                "content_part_buffer.create" => ResponsesClientEventDiscriminatorType.ContentPartBufferCreate,
                "content_part_buffer.delete" => ResponsesClientEventDiscriminatorType.ContentPartBufferDelete,
                "response.steer" => ResponsesClientEventDiscriminatorType.ResponseSteer,
                _ => null,
            };
        }
    }
}