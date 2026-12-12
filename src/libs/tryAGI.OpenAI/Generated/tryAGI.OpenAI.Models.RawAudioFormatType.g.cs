
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum RawAudioFormatType
    {
        /// <summary>
        ///
        /// </summary>
        AudioPcm,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RawAudioFormatTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RawAudioFormatType value)
        {
            return value switch
            {
                RawAudioFormatType.AudioPcm => "audio/pcm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RawAudioFormatType? ToEnum(string value)
        {
            return value switch
            {
                "audio/pcm" => RawAudioFormatType.AudioPcm,
                _ => null,
            };
        }
    }
}