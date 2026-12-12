
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ReturnedInputContentDiscriminatorType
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
    public static class ReturnedInputContentDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReturnedInputContentDiscriminatorType value)
        {
            return value switch
            {
                ReturnedInputContentDiscriminatorType.InputAudio => "input_audio",
                ReturnedInputContentDiscriminatorType.InputFile => "input_file",
                ReturnedInputContentDiscriminatorType.InputImage => "input_image",
                ReturnedInputContentDiscriminatorType.InputText => "input_text",
                ReturnedInputContentDiscriminatorType.InputVideoReference => "input_video_reference",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReturnedInputContentDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "input_audio" => ReturnedInputContentDiscriminatorType.InputAudio,
                "input_file" => ReturnedInputContentDiscriminatorType.InputFile,
                "input_image" => ReturnedInputContentDiscriminatorType.InputImage,
                "input_text" => ReturnedInputContentDiscriminatorType.InputText,
                "input_video_reference" => ReturnedInputContentDiscriminatorType.InputVideoReference,
                _ => null,
            };
        }
    }
}