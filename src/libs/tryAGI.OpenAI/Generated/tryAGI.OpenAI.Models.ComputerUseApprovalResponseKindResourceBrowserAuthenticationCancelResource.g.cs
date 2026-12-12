
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ComputerUseApprovalResponseKindResourceBrowserAuthenticationCancelResource
    {
        /// <summary>
        /// Default Value: browser_authentication
        /// </summary>
        /// <default>"browser_authentication"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "browser_authentication";

        /// <summary>
        /// Default Value: cancel
        /// </summary>
        /// <default>"cancel"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        public string Action { get; set; } = "cancel";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ComputerUseApprovalResponseKindResourceBrowserAuthenticationCancelResource" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: browser_authentication
        /// </param>
        /// <param name="action">
        /// Default Value: cancel
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ComputerUseApprovalResponseKindResourceBrowserAuthenticationCancelResource(
            string type = "browser_authentication",
            string action = "cancel")
        {
            this.Type = type;
            this.Action = action;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ComputerUseApprovalResponseKindResourceBrowserAuthenticationCancelResource" /> class.
        /// </summary>
        public ComputerUseApprovalResponseKindResourceBrowserAuthenticationCancelResource()
        {
        }

    }
}