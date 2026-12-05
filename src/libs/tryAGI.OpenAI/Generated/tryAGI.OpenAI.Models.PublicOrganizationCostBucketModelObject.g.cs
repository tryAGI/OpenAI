
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: bucket
    /// </summary>
    public enum PublicOrganizationCostBucketModelObject
    {
        /// <summary>
        ///
        /// </summary>
        Bucket,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicOrganizationCostBucketModelObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicOrganizationCostBucketModelObject value)
        {
            return value switch
            {
                PublicOrganizationCostBucketModelObject.Bucket => "bucket",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicOrganizationCostBucketModelObject? ToEnum(string value)
        {
            return value switch
            {
                "bucket" => PublicOrganizationCostBucketModelObject.Bucket,
                _ => null,
            };
        }
    }
}