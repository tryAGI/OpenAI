
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: organization
    /// </summary>
    public enum TypedOrganizationResourceObject
    {
        /// <summary>
        ///
        /// </summary>
        Organization,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TypedOrganizationResourceObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TypedOrganizationResourceObject value)
        {
            return value switch
            {
                TypedOrganizationResourceObject.Organization => "organization",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TypedOrganizationResourceObject? ToEnum(string value)
        {
            return value switch
            {
                "organization" => TypedOrganizationResourceObject.Organization,
                _ => null,
            };
        }
    }
}