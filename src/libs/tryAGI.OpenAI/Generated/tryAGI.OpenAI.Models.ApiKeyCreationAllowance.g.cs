
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ApiKeyCreationAllowance
    {
        /// <summary>
        /// Whether new keys of this type can be created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Allowed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyCreationAllowance" /> class.
        /// </summary>
        /// <param name="allowed">
        /// Whether new keys of this type can be created.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiKeyCreationAllowance(
            bool allowed)
        {
            this.Allowed = allowed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyCreationAllowance" /> class.
        /// </summary>
        public ApiKeyCreationAllowance()
        {
        }

    }
}