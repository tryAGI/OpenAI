
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateEmailParams
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org_owners")]
        public bool? OrgOwners { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_owners")]
        public bool? ProjectOwners { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("addresses")]
        public global::System.Collections.Generic.IList<string>? Addresses { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEmailParams" /> class.
        /// </summary>
        /// <param name="enabled"></param>
        /// <param name="orgOwners"></param>
        /// <param name="projectOwners"></param>
        /// <param name="addresses"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateEmailParams(
            bool? enabled,
            bool? orgOwners,
            bool? projectOwners,
            global::System.Collections.Generic.IList<string>? addresses)
        {
            this.Enabled = enabled;
            this.OrgOwners = orgOwners;
            this.ProjectOwners = projectOwners;
            this.Addresses = addresses;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEmailParams" /> class.
        /// </summary>
        public UpdateEmailParams()
        {
        }

    }
}