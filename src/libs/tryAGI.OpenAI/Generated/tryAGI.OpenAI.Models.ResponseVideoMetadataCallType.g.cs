
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: video_metadata_call
    /// </summary>
    public enum ResponseVideoMetadataCallType
    {
        /// <summary>
        ///
        /// </summary>
        VideoMetadataCall,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseVideoMetadataCallTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseVideoMetadataCallType value)
        {
            return value switch
            {
                ResponseVideoMetadataCallType.VideoMetadataCall => "video_metadata_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseVideoMetadataCallType? ToEnum(string value)
        {
            return value switch
            {
                "video_metadata_call" => ResponseVideoMetadataCallType.VideoMetadataCall,
                _ => null,
            };
        }
    }
}