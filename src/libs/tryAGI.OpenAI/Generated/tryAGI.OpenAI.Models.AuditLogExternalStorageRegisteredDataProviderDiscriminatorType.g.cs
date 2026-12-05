
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum AuditLogExternalStorageRegisteredDataProviderDiscriminatorType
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
    public static class AuditLogExternalStorageRegisteredDataProviderDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogExternalStorageRegisteredDataProviderDiscriminatorType value)
        {
            return value switch
            {
                AuditLogExternalStorageRegisteredDataProviderDiscriminatorType.Aws => "aws",
                AuditLogExternalStorageRegisteredDataProviderDiscriminatorType.Azure => "azure",
                AuditLogExternalStorageRegisteredDataProviderDiscriminatorType.CustomEndpoint => "custom_endpoint",
                AuditLogExternalStorageRegisteredDataProviderDiscriminatorType.Gcp => "gcp",
                AuditLogExternalStorageRegisteredDataProviderDiscriminatorType.Oci => "oci",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogExternalStorageRegisteredDataProviderDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "aws" => AuditLogExternalStorageRegisteredDataProviderDiscriminatorType.Aws,
                "azure" => AuditLogExternalStorageRegisteredDataProviderDiscriminatorType.Azure,
                "custom_endpoint" => AuditLogExternalStorageRegisteredDataProviderDiscriminatorType.CustomEndpoint,
                "gcp" => AuditLogExternalStorageRegisteredDataProviderDiscriminatorType.Gcp,
                "oci" => AuditLogExternalStorageRegisteredDataProviderDiscriminatorType.Oci,
                _ => null,
            };
        }
    }
}