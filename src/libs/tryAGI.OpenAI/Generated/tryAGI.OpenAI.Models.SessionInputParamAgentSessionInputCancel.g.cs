
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Cancels the session's active turn.
    /// </summary>
    public sealed partial class SessionInputParamAgentSessionInputCancel
    {
        /// <summary>
        /// The type of the object. Always `agent.session.input.cancel`.<br/>
        /// Default Value: agent.session.input.cancel
        /// </summary>
        /// <default>"agent.session.input.cancel"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "agent.session.input.cancel";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionInputParamAgentSessionInputCancel" /> class.
        /// </summary>
        /// <param name="type">
        /// The type of the object. Always `agent.session.input.cancel`.<br/>
        /// Default Value: agent.session.input.cancel
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SessionInputParamAgentSessionInputCancel(
            string type = "agent.session.input.cancel")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SessionInputParamAgentSessionInputCancel" /> class.
        /// </summary>
        public SessionInputParamAgentSessionInputCancel()
        {
        }

    }
}