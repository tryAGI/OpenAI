
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Instruction for updating an existing file via the apply_patch tool.
    /// </summary>
    public sealed partial class BetaApplyPatchUpdateFileOperationParam
    {
        /// <summary>
        /// The operation type. Always `update_file`.<br/>
        /// Default Value: update_file
        /// </summary>
        /// <default>"update_file"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "update_file";

        /// <summary>
        /// Path of the file to update relative to the workspace root.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// Unified diff content to apply to the existing file.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("diff")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Diff { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaApplyPatchUpdateFileOperationParam" /> class.
        /// </summary>
        /// <param name="path">
        /// Path of the file to update relative to the workspace root.
        /// </param>
        /// <param name="diff">
        /// Unified diff content to apply to the existing file.
        /// </param>
        /// <param name="type">
        /// The operation type. Always `update_file`.<br/>
        /// Default Value: update_file
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaApplyPatchUpdateFileOperationParam(
            string path,
            string diff,
            string type = "update_file")
        {
            this.Type = type;
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.Diff = diff ?? throw new global::System.ArgumentNullException(nameof(diff));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaApplyPatchUpdateFileOperationParam" /> class.
        /// </summary>
        public BetaApplyPatchUpdateFileOperationParam()
        {
        }

    }
}