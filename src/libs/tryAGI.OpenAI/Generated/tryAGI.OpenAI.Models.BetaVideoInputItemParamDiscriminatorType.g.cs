
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaVideoInputItemParamDiscriminatorType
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
    public static class BetaVideoInputItemParamDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaVideoInputItemParamDiscriminatorType value)
        {
            return value switch
            {
                BetaVideoInputItemParamDiscriminatorType.VideoMetadataCall => "video_metadata_call",
                BetaVideoInputItemParamDiscriminatorType.VideoMetadataCallOutput => "video_metadata_call_output",
                BetaVideoInputItemParamDiscriminatorType.VideoReadCall => "video_read_call",
                BetaVideoInputItemParamDiscriminatorType.VideoReadCallOutput => "video_read_call_output",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaVideoInputItemParamDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "video_metadata_call" => BetaVideoInputItemParamDiscriminatorType.VideoMetadataCall,
                "video_metadata_call_output" => BetaVideoInputItemParamDiscriminatorType.VideoMetadataCallOutput,
                "video_read_call" => BetaVideoInputItemParamDiscriminatorType.VideoReadCall,
                "video_read_call_output" => BetaVideoInputItemParamDiscriminatorType.VideoReadCallOutput,
                _ => null,
            };
        }
    }
}