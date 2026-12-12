
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaAdditionalToolsItemParam
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::tryAGI.OpenAI.BetaAgentTagParam? Agent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// The item type. Always `additional_tools`.<br/>
        /// Default Value: additional_tools
        /// </summary>
        /// <default>"additional_tools"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "additional_tools";

        /// <summary>
        /// The role that provided the additional tools. Only `developer` is supported.<br/>
        /// Default Value: developer
        /// </summary>
        /// <default>"developer"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public string Role { get; set; } = "developer";

        /// <summary>
        /// A list of additional tools made available at this item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaReplayTool> Tools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAdditionalToolsItemParam" /> class.
        /// </summary>
        /// <param name="tools">
        /// A list of additional tools made available at this item.
        /// </param>
        /// <param name="agent"></param>
        /// <param name="id"></param>
        /// <param name="type">
        /// The item type. Always `additional_tools`.<br/>
        /// Default Value: additional_tools
        /// </param>
        /// <param name="role">
        /// The role that provided the additional tools. Only `developer` is supported.<br/>
        /// Default Value: developer
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaAdditionalToolsItemParam(
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.BetaReplayTool> tools,
            global::tryAGI.OpenAI.BetaAgentTagParam? agent,
            string? id,
            string type = "additional_tools",
            string role = "developer")
        {
            this.Agent = agent;
            this.Id = id;
            this.Type = type;
            this.Role = role;
            this.Tools = tools ?? throw new global::System.ArgumentNullException(nameof(tools));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaAdditionalToolsItemParam" /> class.
        /// </summary>
        public BetaAdditionalToolsItemParam()
        {
        }

    }
}