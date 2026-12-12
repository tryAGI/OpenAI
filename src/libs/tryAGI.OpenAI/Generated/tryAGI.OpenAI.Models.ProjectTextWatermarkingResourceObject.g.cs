
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: project.text_watermarking
    /// </summary>
    public enum ProjectTextWatermarkingResourceObject
    {
        /// <summary>
        ///
        /// </summary>
        ProjectTextWatermarking,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectTextWatermarkingResourceObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectTextWatermarkingResourceObject value)
        {
            return value switch
            {
                ProjectTextWatermarkingResourceObject.ProjectTextWatermarking => "project.text_watermarking",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectTextWatermarkingResourceObject? ToEnum(string value)
        {
            return value switch
            {
                "project.text_watermarking" => ProjectTextWatermarkingResourceObject.ProjectTextWatermarking,
                _ => null,
            };
        }
    }
}