
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: organization.text_watermarking
    /// </summary>
    public enum OrganizationTextWatermarkingResourceObject
    {
        /// <summary>
        ///
        /// </summary>
        OrganizationTextWatermarking,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OrganizationTextWatermarkingResourceObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OrganizationTextWatermarkingResourceObject value)
        {
            return value switch
            {
                OrganizationTextWatermarkingResourceObject.OrganizationTextWatermarking => "organization.text_watermarking",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OrganizationTextWatermarkingResourceObject? ToEnum(string value)
        {
            return value switch
            {
                "organization.text_watermarking" => OrganizationTextWatermarkingResourceObject.OrganizationTextWatermarking,
                _ => null,
            };
        }
    }
}