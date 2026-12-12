
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum VideoModality
    {
        /// <summary>
        ///
        /// </summary>
        Audio,
        /// <summary>
        ///
        /// </summary>
        Frames,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VideoModalityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoModality value)
        {
            return value switch
            {
                VideoModality.Audio => "audio",
                VideoModality.Frames => "frames",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoModality? ToEnum(string value)
        {
            return value switch
            {
                "audio" => VideoModality.Audio,
                "frames" => VideoModality.Frames,
                _ => null,
            };
        }
    }
}