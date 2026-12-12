
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: all
    /// </summary>
    public enum UpdateOrganizationServiceTierSettingsBodyEnabledTiers
    {
        /// <summary>
        ///
        /// </summary>
        All,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateOrganizationServiceTierSettingsBodyEnabledTiersExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateOrganizationServiceTierSettingsBodyEnabledTiers value)
        {
            return value switch
            {
                UpdateOrganizationServiceTierSettingsBodyEnabledTiers.All => "all",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateOrganizationServiceTierSettingsBodyEnabledTiers? ToEnum(string value)
        {
            return value switch
            {
                "all" => UpdateOrganizationServiceTierSettingsBodyEnabledTiers.All,
                _ => null,
            };
        }
    }
}