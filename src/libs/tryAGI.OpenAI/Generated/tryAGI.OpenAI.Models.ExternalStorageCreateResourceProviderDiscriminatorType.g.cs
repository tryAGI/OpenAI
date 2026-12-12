
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ExternalStorageCreateResourceProviderDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Aws,
        /// <summary>
        ///
        /// </summary>
        Azure,
        /// <summary>
        ///
        /// </summary>
        CustomEndpoint,
        /// <summary>
        ///
        /// </summary>
        Gcp,
        /// <summary>
        ///
        /// </summary>
        Oci,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ExternalStorageCreateResourceProviderDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ExternalStorageCreateResourceProviderDiscriminatorType value)
        {
            return value switch
            {
                ExternalStorageCreateResourceProviderDiscriminatorType.Aws => "aws",
                ExternalStorageCreateResourceProviderDiscriminatorType.Azure => "azure",
                ExternalStorageCreateResourceProviderDiscriminatorType.CustomEndpoint => "custom_endpoint",
                ExternalStorageCreateResourceProviderDiscriminatorType.Gcp => "gcp",
                ExternalStorageCreateResourceProviderDiscriminatorType.Oci => "oci",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ExternalStorageCreateResourceProviderDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "aws" => ExternalStorageCreateResourceProviderDiscriminatorType.Aws,
                "azure" => ExternalStorageCreateResourceProviderDiscriminatorType.Azure,
                "custom_endpoint" => ExternalStorageCreateResourceProviderDiscriminatorType.CustomEndpoint,
                "gcp" => ExternalStorageCreateResourceProviderDiscriminatorType.Gcp,
                "oci" => ExternalStorageCreateResourceProviderDiscriminatorType.Oci,
                _ => null,
            };
        }
    }
}