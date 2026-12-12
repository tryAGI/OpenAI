
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaResponsesClientEventDiscriminatorType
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
        ResponseInject,
        /// <summary>
        ///
        /// </summary>
        ResponseSteer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaResponsesClientEventDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaResponsesClientEventDiscriminatorType value)
        {
            return value switch
            {
                BetaResponsesClientEventDiscriminatorType.ContentPartBufferAppend => "content_part_buffer.append",
                BetaResponsesClientEventDiscriminatorType.ContentPartBufferCreate => "content_part_buffer.create",
                BetaResponsesClientEventDiscriminatorType.ContentPartBufferDelete => "content_part_buffer.delete",
                BetaResponsesClientEventDiscriminatorType.ResponseInject => "response.inject",
                BetaResponsesClientEventDiscriminatorType.ResponseSteer => "response.steer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaResponsesClientEventDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "content_part_buffer.append" => BetaResponsesClientEventDiscriminatorType.ContentPartBufferAppend,
                "content_part_buffer.create" => BetaResponsesClientEventDiscriminatorType.ContentPartBufferCreate,
                "content_part_buffer.delete" => BetaResponsesClientEventDiscriminatorType.ContentPartBufferDelete,
                "response.inject" => BetaResponsesClientEventDiscriminatorType.ResponseInject,
                "response.steer" => BetaResponsesClientEventDiscriminatorType.ResponseSteer,
                _ => null,
            };
        }
    }
}