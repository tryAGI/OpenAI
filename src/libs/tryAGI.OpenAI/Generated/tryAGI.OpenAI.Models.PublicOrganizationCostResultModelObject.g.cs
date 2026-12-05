
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: organization.costs.result
    /// </summary>
    public enum PublicOrganizationCostResultModelObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganizationCostsResult,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicOrganizationCostResultModelObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicOrganizationCostResultModelObject value)
        {
            return value switch
            {
                PublicOrganizationCostResultModelObject.OrganizationCostsResult => "organization.costs.result",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicOrganizationCostResultModelObject? ToEnum(string value)
        {
            return value switch
            {
                "organization.costs.result" => PublicOrganizationCostResultModelObject.OrganizationCostsResult,
                _ => null,
            };
        }
    }
}