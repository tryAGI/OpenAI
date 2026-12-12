
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AuditLogExternalStorageRegisteredDataProviderDiscriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.AuditLogExternalStorageRegisteredDataProviderDiscriminatorTypeJsonConverter))]
        public global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderDiscriminatorType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogExternalStorageRegisteredDataProviderDiscriminator" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AuditLogExternalStorageRegisteredDataProviderDiscriminator(
            global::tryAGI.OpenAI.AuditLogExternalStorageRegisteredDataProviderDiscriminatorType? type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditLogExternalStorageRegisteredDataProviderDiscriminator" /> class.
        /// </summary>
        public AuditLogExternalStorageRegisteredDataProviderDiscriminator()
        {
        }

    }
}