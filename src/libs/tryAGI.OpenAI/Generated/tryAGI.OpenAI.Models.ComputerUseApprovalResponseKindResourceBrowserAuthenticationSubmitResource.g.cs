
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ComputerUseApprovalResponseKindResourceBrowserAuthenticationSubmitResource
    {
        /// <summary>
        /// Default Value: browser_authentication
        /// </summary>
        /// <default>"browser_authentication"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "browser_authentication";

        /// <summary>
        /// Default Value: submit
        /// </summary>
        /// <default>"submit"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        public string Action { get; set; } = "submit";

        /// <summary>
        /// The chosen sign-in method, or null when no options were offered.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("selected_option")]
        public string? SelectedOption { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ComputerUseApprovalResponseKindResourceBrowserAuthenticationSubmitResource" /> class.
        /// </summary>
        /// <param name="selectedOption">
        /// The chosen sign-in method, or null when no options were offered.
        /// </param>
        /// <param name="type">
        /// Default Value: browser_authentication
        /// </param>
        /// <param name="action">
        /// Default Value: submit
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ComputerUseApprovalResponseKindResourceBrowserAuthenticationSubmitResource(
            string? selectedOption,
            string type = "browser_authentication",
            string action = "submit")
        {
            this.Type = type;
            this.Action = action;
            this.SelectedOption = selectedOption;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ComputerUseApprovalResponseKindResourceBrowserAuthenticationSubmitResource" /> class.
        /// </summary>
        public ComputerUseApprovalResponseKindResourceBrowserAuthenticationSubmitResource()
        {
        }

    }
}