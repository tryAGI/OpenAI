
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: video_read_call
    /// </summary>
    public enum ResponseVideoReadCallType
    {
        /// <summary>
        ///
        /// </summary>
        VideoReadCall,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseVideoReadCallTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseVideoReadCallType value)
        {
            return value switch
            {
                ResponseVideoReadCallType.VideoReadCall => "video_read_call",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseVideoReadCallType? ToEnum(string value)
        {
            return value switch
            {
                "video_read_call" => ResponseVideoReadCallType.VideoReadCall,
                _ => null,
            };
        }
    }
}