
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: video_read
    /// </summary>
    public enum ResponseVideoReadToolType
    {
        /// <summary>
        ///
        /// </summary>
        VideoRead,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseVideoReadToolTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseVideoReadToolType value)
        {
            return value switch
            {
                ResponseVideoReadToolType.VideoRead => "video_read",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseVideoReadToolType? ToEnum(string value)
        {
            return value switch
            {
                "video_read" => ResponseVideoReadToolType.VideoRead,
                _ => null,
            };
        }
    }
}