
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ProjectApiKeyStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Inactive,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectApiKeyStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectApiKeyStatus value)
        {
            return value switch
            {
                ProjectApiKeyStatus.Active => "active",
                ProjectApiKeyStatus.Inactive => "inactive",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectApiKeyStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => ProjectApiKeyStatus.Active,
                "inactive" => ProjectApiKeyStatus.Inactive,
                _ => null,
            };
        }
    }
}