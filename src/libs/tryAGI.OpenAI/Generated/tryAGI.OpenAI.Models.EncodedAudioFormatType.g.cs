
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum EncodedAudioFormatType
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
    public static class EncodedAudioFormatTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EncodedAudioFormatType value)
        {
            return value switch
            {
                EncodedAudioFormatType.AudioMp4 => "audio/mp4",
                EncodedAudioFormatType.AudioMpeg => "audio/mpeg",
                EncodedAudioFormatType.AudioOgg => "audio/ogg",
                EncodedAudioFormatType.AudioWav => "audio/wav",
                EncodedAudioFormatType.AudioWebm => "audio/webm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EncodedAudioFormatType? ToEnum(string value)
        {
            return value switch
            {
                "audio/mp4" => EncodedAudioFormatType.AudioMp4,
                "audio/mpeg" => EncodedAudioFormatType.AudioMpeg,
                "audio/ogg" => EncodedAudioFormatType.AudioOgg,
                "audio/wav" => EncodedAudioFormatType.AudioWav,
                "audio/webm" => EncodedAudioFormatType.AudioWebm,
                _ => null,
            };
        }
    }
}