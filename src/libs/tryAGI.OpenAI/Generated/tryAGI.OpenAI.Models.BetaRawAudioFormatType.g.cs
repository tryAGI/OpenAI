
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaRawAudioFormatType
    {
        /// <summary>
        ///
        /// </summary>
        AudioPcm,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaRawAudioFormatTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaRawAudioFormatType value)
        {
            return value switch
            {
                BetaRawAudioFormatType.AudioPcm => "audio/pcm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaRawAudioFormatType? ToEnum(string value)
        {
            return value switch
            {
                "audio/pcm" => BetaRawAudioFormatType.AudioPcm,
                _ => null,
            };
        }
    }
}