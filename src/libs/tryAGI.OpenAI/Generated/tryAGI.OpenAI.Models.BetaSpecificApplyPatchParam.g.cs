
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Forces the model to call the apply_patch tool when executing a tool call.
    /// </summary>
    public sealed partial class BetaSpecificApplyPatchParam
    {
        /// <summary>
        /// The tool to call. Always `apply_patch`.<br/>
        /// Default Value: apply_patch
        /// </summary>
        /// <default>"apply_patch"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "apply_patch";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpecificApplyPatchParam" /> class.
        /// </summary>
        /// <param name="type">
        /// The tool to call. Always `apply_patch`.<br/>
        /// Default Value: apply_patch
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaSpecificApplyPatchParam(
            string type = "apply_patch")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpecificApplyPatchParam" /> class.
        /// </summary>
        public BetaSpecificApplyPatchParam()
        {
        }

    }
}