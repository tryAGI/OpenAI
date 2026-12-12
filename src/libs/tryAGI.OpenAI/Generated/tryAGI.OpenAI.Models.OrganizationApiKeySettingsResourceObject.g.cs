
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: organization.api_key_settings
    /// </summary>
    public enum OrganizationApiKeySettingsResourceObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganizationApiKeySettings,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OrganizationApiKeySettingsResourceObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OrganizationApiKeySettingsResourceObject value)
        {
            return value switch
            {
                OrganizationApiKeySettingsResourceObject.OrganizationApiKeySettings => "organization.api_key_settings",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OrganizationApiKeySettingsResourceObject? ToEnum(string value)
        {
            return value switch
            {
                "organization.api_key_settings" => OrganizationApiKeySettingsResourceObject.OrganizationApiKeySettings,
                _ => null,
            };
        }
    }
}