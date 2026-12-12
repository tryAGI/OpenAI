
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Access-program settings to use when counting input tokens.
    /// </summary>
    public sealed partial class BetaTokenCountAccessProgramsParam
    {
        /// <summary>
        /// The Cyber mode to use when counting input tokens. Use the same mode as your generation request. Supported values are `standard`, `daybreak_blue`, and `daybreak_red`. If omitted, counting uses Standard and does not automatically select a Daybreak mode from the model or workspace access. Selecting a mode for counting does not authorize generation or grant access to that mode. A generation request independently applies its model and access requirements.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cyber")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaCyberAccessProgramEnumJsonConverter))]
        public global::tryAGI.OpenAI.BetaCyberAccessProgramEnum? Cyber { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTokenCountAccessProgramsParam" /> class.
        /// </summary>
        /// <param name="cyber">
        /// The Cyber mode to use when counting input tokens. Use the same mode as your generation request. Supported values are `standard`, `daybreak_blue`, and `daybreak_red`. If omitted, counting uses Standard and does not automatically select a Daybreak mode from the model or workspace access. Selecting a mode for counting does not authorize generation or grant access to that mode. A generation request independently applies its model and access requirements.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaTokenCountAccessProgramsParam(
            global::tryAGI.OpenAI.BetaCyberAccessProgramEnum? cyber)
        {
            this.Cyber = cyber;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTokenCountAccessProgramsParam" /> class.
        /// </summary>
        public BetaTokenCountAccessProgramsParam()
        {
        }

    }
}