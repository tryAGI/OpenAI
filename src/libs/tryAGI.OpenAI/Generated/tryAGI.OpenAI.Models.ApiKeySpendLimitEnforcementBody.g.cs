
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ApiKeySpendLimitEnforcementBody
    {
        /// <summary>
        /// The status is `enforcing` while the spend limit is blocking requests made with this API key, and `inactive` otherwise.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.ApiKeySpendLimitEnforcementStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.ApiKeySpendLimitEnforcementStatus Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeySpendLimitEnforcementBody" /> class.
        /// </summary>
        /// <param name="status">
        /// The status is `enforcing` while the spend limit is blocking requests made with this API key, and `inactive` otherwise.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiKeySpendLimitEnforcementBody(
            global::tryAGI.OpenAI.ApiKeySpendLimitEnforcementStatus status)
        {
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeySpendLimitEnforcementBody" /> class.
        /// </summary>
        public ApiKeySpendLimitEnforcementBody()
        {
        }

    }
}