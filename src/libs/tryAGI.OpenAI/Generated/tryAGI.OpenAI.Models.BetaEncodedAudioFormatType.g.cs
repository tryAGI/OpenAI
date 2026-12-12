
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaEncodedAudioFormatType
    {
        /// <summary>
        ///
        /// </summary>
        AudioMp4,
        /// <summary>
        ///
        /// </summary>
        AudioMpeg,
        /// <summary>
        ///
        /// </summary>
        AudioOgg,
        /// <summary>
        ///
        /// </summary>
        AudioWav,
        /// <summary>
        ///
        /// </summary>
        AudioWebm,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaEncodedAudioFormatTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaEncodedAudioFormatType value)
        {
            return value switch
            {
                BetaEncodedAudioFormatType.AudioMp4 => "audio/mp4",
                BetaEncodedAudioFormatType.AudioMpeg => "audio/mpeg",
                BetaEncodedAudioFormatType.AudioOgg => "audio/ogg",
                BetaEncodedAudioFormatType.AudioWav => "audio/wav",
                BetaEncodedAudioFormatType.AudioWebm => "audio/webm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaEncodedAudioFormatType? ToEnum(string value)
        {
            return value switch
            {
                "audio/mp4" => BetaEncodedAudioFormatType.AudioMp4,
                "audio/mpeg" => BetaEncodedAudioFormatType.AudioMpeg,
                "audio/ogg" => BetaEncodedAudioFormatType.AudioOgg,
                "audio/wav" => BetaEncodedAudioFormatType.AudioWav,
                "audio/webm" => BetaEncodedAudioFormatType.AudioWebm,
                _ => null,
            };
        }
    }
}