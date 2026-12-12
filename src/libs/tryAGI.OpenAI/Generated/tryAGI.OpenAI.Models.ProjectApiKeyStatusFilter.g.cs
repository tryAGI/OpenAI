
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ProjectApiKeyStatusFilter
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Inactive,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectApiKeyStatusFilterExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectApiKeyStatusFilter value)
        {
            return value switch
            {
                ProjectApiKeyStatusFilter.Active => "active",
                ProjectApiKeyStatusFilter.All => "all",
                ProjectApiKeyStatusFilter.Inactive => "inactive",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectApiKeyStatusFilter? ToEnum(string value)
        {
            return value switch
            {
                "active" => ProjectApiKeyStatusFilter.Active,
                "all" => ProjectApiKeyStatusFilter.All,
                "inactive" => ProjectApiKeyStatusFilter.Inactive,
                _ => null,
            };
        }
    }
}