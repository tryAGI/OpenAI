
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: video_metadata_call_output
    /// </summary>
    public enum ResponseVideoMetadataCallOutputType
    {
        /// <summary>
        ///
        /// </summary>
        VideoMetadataCallOutput,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseVideoMetadataCallOutputTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseVideoMetadataCallOutputType value)
        {
            return value switch
            {
                ResponseVideoMetadataCallOutputType.VideoMetadataCallOutput => "video_metadata_call_output",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseVideoMetadataCallOutputType? ToEnum(string value)
        {
            return value switch
            {
                "video_metadata_call_output" => ResponseVideoMetadataCallOutputType.VideoMetadataCallOutput,
                _ => null,
            };
        }
    }
}