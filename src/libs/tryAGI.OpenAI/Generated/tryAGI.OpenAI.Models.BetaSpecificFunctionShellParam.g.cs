
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Forces the model to call the shell tool when a tool call is required.
    /// </summary>
    public sealed partial class BetaSpecificFunctionShellParam
    {
        /// <summary>
        /// The tool to call. Always `shell`.<br/>
        /// Default Value: shell
        /// </summary>
        /// <default>"shell"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "shell";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpecificFunctionShellParam" /> class.
        /// </summary>
        /// <param name="type">
        /// The tool to call. Always `shell`.<br/>
        /// Default Value: shell
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaSpecificFunctionShellParam(
            string type = "shell")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSpecificFunctionShellParam" /> class.
        /// </summary>
        public BetaSpecificFunctionShellParam()
        {
        }

    }
}