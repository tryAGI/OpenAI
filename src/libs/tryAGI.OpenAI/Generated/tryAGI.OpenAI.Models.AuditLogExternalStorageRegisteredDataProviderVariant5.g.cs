
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Registration of a custom endpoint. The audit event records only the provider type.
    /// </summary>
    public sealed partial class AuditLogExternalStorageRegisteredDataProviderVariant5
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"custom_endpoint"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "custom_endpoint";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogExternalStorageRegisteredDataProviderVariant5" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogExternalStorageRegisteredDataProviderVariant5(
            string type = "custom_endpoint")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogExternalStorageRegisteredDataProviderVariant5" /> class.
        /// </summary>
        public AuditLogExternalStorageRegisteredDataProviderVariant5()
        {
        }

    }
}