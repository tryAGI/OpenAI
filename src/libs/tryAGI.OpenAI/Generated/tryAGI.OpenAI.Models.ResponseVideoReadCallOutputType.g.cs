
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: video_read_call_output
    /// </summary>
    public enum ResponseVideoReadCallOutputType
    {
        /// <summary>
        ///
        /// </summary>
        VideoReadCallOutput,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseVideoReadCallOutputTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseVideoReadCallOutputType value)
        {
            return value switch
            {
                ResponseVideoReadCallOutputType.VideoReadCallOutput => "video_read_call_output",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseVideoReadCallOutputType? ToEnum(string value)
        {
            return value switch
            {
                "video_read_call_output" => ResponseVideoReadCallOutputType.VideoReadCallOutput,
                _ => null,
            };
        }
    }
}