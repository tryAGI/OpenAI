
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: input_video_reference
    /// </summary>
    public enum ResponseHostedVideoReferenceType
    {
        /// <summary>
        ///
        /// </summary>
        InputVideoReference,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseHostedVideoReferenceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseHostedVideoReferenceType value)
        {
            return value switch
            {
                ResponseHostedVideoReferenceType.InputVideoReference => "input_video_reference",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseHostedVideoReferenceType? ToEnum(string value)
        {
            return value switch
            {
                "input_video_reference" => ResponseHostedVideoReferenceType.InputVideoReference,
                _ => null,
            };
        }
    }
}