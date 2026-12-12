
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: input_audio
    /// </summary>
    public enum InputAudioContentType
    {
        /// <summary>
        ///
        /// </summary>
        InputAudio,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class InputAudioContentTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this InputAudioContentType value)
        {
            return value switch
            {
                InputAudioContentType.InputAudio => "input_audio",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static InputAudioContentType? ToEnum(string value)
        {
            return value switch
            {
                "input_audio" => InputAudioContentType.InputAudio,
                _ => null,
            };
        }
    }
}