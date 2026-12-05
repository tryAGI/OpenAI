
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: organization.service_tier_settings
    /// </summary>
    public enum OrganizationServiceTierSettingsResourceObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganizationServiceTierSettings,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OrganizationServiceTierSettingsResourceObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OrganizationServiceTierSettingsResourceObject value)
        {
            return value switch
            {
                OrganizationServiceTierSettingsResourceObject.OrganizationServiceTierSettings => "organization.service_tier_settings",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OrganizationServiceTierSettingsResourceObject? ToEnum(string value)
        {
            return value switch
            {
                "organization.service_tier_settings" => OrganizationServiceTierSettingsResourceObject.OrganizationServiceTierSettings,
                _ => null,
            };
        }
    }
}