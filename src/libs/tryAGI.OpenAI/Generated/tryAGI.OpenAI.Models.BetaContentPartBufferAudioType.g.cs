
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaContentPartBufferAudioType
    {
        /// <summary>
        ///
        /// </summary>
        InputAudio,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaContentPartBufferAudioTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaContentPartBufferAudioType value)
        {
            return value switch
            {
                BetaContentPartBufferAudioType.InputAudio => "input_audio",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaContentPartBufferAudioType? ToEnum(string value)
        {
            return value switch
            {
                "input_audio" => BetaContentPartBufferAudioType.InputAudio,
                _ => null,
            };
        }
    }
}