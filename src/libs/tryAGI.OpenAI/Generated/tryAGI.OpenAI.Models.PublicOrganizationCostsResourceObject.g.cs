
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: page
    /// </summary>
    public enum PublicOrganizationCostsResourceObject
    {
        /// <summary>
        ///
        /// </summary>
        Page,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicOrganizationCostsResourceObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicOrganizationCostsResourceObject value)
        {
            return value switch
            {
                PublicOrganizationCostsResourceObject.Page => "page",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicOrganizationCostsResourceObject? ToEnum(string value)
        {
            return value switch
            {
                "page" => PublicOrganizationCostsResourceObject.Page,
                _ => null,
            };
        }
    }
}