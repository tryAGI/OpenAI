
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum VideoInputItemParamDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        VideoMetadataCall,
        /// <summary>
        ///
        /// </summary>
        VideoMetadataCallOutput,
        /// <summary>
        ///
        /// </summary>
        VideoReadCall,
        /// <summary>
        ///
        /// </summary>
        VideoReadCallOutput,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoInputItemParamDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoInputItemParamDiscriminatorType value)
        {
            return value switch
            {
                VideoInputItemParamDiscriminatorType.VideoMetadataCall => "video_metadata_call",
                VideoInputItemParamDiscriminatorType.VideoMetadataCallOutput => "video_metadata_call_output",
                VideoInputItemParamDiscriminatorType.VideoReadCall => "video_read_call",
                VideoInputItemParamDiscriminatorType.VideoReadCallOutput => "video_read_call_output",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoInputItemParamDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "video_metadata_call" => VideoInputItemParamDiscriminatorType.VideoMetadataCall,
                "video_metadata_call_output" => VideoInputItemParamDiscriminatorType.VideoMetadataCallOutput,
                "video_read_call" => VideoInputItemParamDiscriminatorType.VideoReadCall,
                "video_read_call_output" => VideoInputItemParamDiscriminatorType.VideoReadCallOutput,
                _ => null,
            };
        }
    }
}