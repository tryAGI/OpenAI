
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaReturnedInputContentDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        InputAudio,
        /// <summary>
        ///
        /// </summary>
        InputFile,
        /// <summary>
        ///
        /// </summary>
        InputImage,
        /// <summary>
        ///
        /// </summary>
        InputText,
        /// <summary>
        ///
        /// </summary>
        InputVideoReference,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaReturnedInputContentDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaReturnedInputContentDiscriminatorType value)
        {
            return value switch
            {
                BetaReturnedInputContentDiscriminatorType.InputAudio => "input_audio",
                BetaReturnedInputContentDiscriminatorType.InputFile => "input_file",
                BetaReturnedInputContentDiscriminatorType.InputImage => "input_image",
                BetaReturnedInputContentDiscriminatorType.InputText => "input_text",
                BetaReturnedInputContentDiscriminatorType.InputVideoReference => "input_video_reference",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaReturnedInputContentDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "input_audio" => BetaReturnedInputContentDiscriminatorType.InputAudio,
                "input_file" => BetaReturnedInputContentDiscriminatorType.InputFile,
                "input_image" => BetaReturnedInputContentDiscriminatorType.InputImage,
                "input_text" => BetaReturnedInputContentDiscriminatorType.InputText,
                "input_video_reference" => BetaReturnedInputContentDiscriminatorType.InputVideoReference,
                _ => null,
            };
        }
    }
}