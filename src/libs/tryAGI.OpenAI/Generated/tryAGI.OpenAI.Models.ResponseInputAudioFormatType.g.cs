
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseInputAudioFormatType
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
        AudioPcm,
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
    public static class ResponseInputAudioFormatTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseInputAudioFormatType value)
        {
            return value switch
            {
                ResponseInputAudioFormatType.AudioMp4 => "audio/mp4",
                ResponseInputAudioFormatType.AudioMpeg => "audio/mpeg",
                ResponseInputAudioFormatType.AudioOgg => "audio/ogg",
                ResponseInputAudioFormatType.AudioPcm => "audio/pcm",
                ResponseInputAudioFormatType.AudioWav => "audio/wav",
                ResponseInputAudioFormatType.AudioWebm => "audio/webm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseInputAudioFormatType? ToEnum(string value)
        {
            return value switch
            {
                "audio/mp4" => ResponseInputAudioFormatType.AudioMp4,
                "audio/mpeg" => ResponseInputAudioFormatType.AudioMpeg,
                "audio/ogg" => ResponseInputAudioFormatType.AudioOgg,
                "audio/pcm" => ResponseInputAudioFormatType.AudioPcm,
                "audio/wav" => ResponseInputAudioFormatType.AudioWav,
                "audio/webm" => ResponseInputAudioFormatType.AudioWebm,
                _ => null,
            };
        }
    }
}