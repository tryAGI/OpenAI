
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ProjectTextWatermarkingSource
    {
        /// <summary>
        ///
        /// </summary>
        OrganizationDefault,
        /// <summary>
        ///
        /// </summary>
        ProjectOverride,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectTextWatermarkingSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectTextWatermarkingSource value)
        {
            return value switch
            {
                ProjectTextWatermarkingSource.OrganizationDefault => "organization_default",
                ProjectTextWatermarkingSource.ProjectOverride => "project_override",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectTextWatermarkingSource? ToEnum(string value)
        {
            return value switch
            {
                "organization_default" => ProjectTextWatermarkingSource.OrganizationDefault,
                "project_override" => ProjectTextWatermarkingSource.ProjectOverride,
                _ => null,
            };
        }
    }
}