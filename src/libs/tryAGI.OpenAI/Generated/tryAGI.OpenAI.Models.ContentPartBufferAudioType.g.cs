
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ContentPartBufferAudioType
    {
        /// <summary>
        ///
        /// </summary>
        InputAudio,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ContentPartBufferAudioTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ContentPartBufferAudioType value)
        {
            return value switch
            {
                ContentPartBufferAudioType.InputAudio => "input_audio",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ContentPartBufferAudioType? ToEnum(string value)
        {
            return value switch
            {
                "input_audio" => ContentPartBufferAudioType.InputAudio,
                _ => null,
            };
        }
    }
}