
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Indicates that the shell call exceeded its configured time limit.
    /// </summary>
    public sealed partial class BetaFunctionShellCallOutputTimeoutOutcome
    {
        /// <summary>
        /// The outcome type. Always `timeout`.<br/>
        /// Default Value: timeout
        /// </summary>
        /// <default>"timeout"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "timeout";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaFunctionShellCallOutputTimeoutOutcome" /> class.
        /// </summary>
        /// <param name="type">
        /// The outcome type. Always `timeout`.<br/>
        /// Default Value: timeout
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaFunctionShellCallOutputTimeoutOutcome(
            string type = "timeout")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaFunctionShellCallOutputTimeoutOutcome" /> class.
        /// </summary>
        public BetaFunctionShellCallOutputTimeoutOutcome()
        {
        }

    }
}