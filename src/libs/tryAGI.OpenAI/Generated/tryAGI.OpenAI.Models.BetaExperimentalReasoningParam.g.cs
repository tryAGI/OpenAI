
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaExperimentalReasoningParam
    {
        /// <summary>
        /// To enable persistent reasoning, set `deadline` to `"24h"`, enable the `clock` tool, and omit `reasoning.effort` or set it to null. Tool results and mid-turn instructions keep the existing deadline. A new user turn after a final answer starts another 24 hours.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("persistent")]
        public global::tryAGI.OpenAI.BetaPersistentReasoningParam? Persistent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaExperimentalReasoningParam" /> class.
        /// </summary>
        /// <param name="persistent">
        /// To enable persistent reasoning, set `deadline` to `"24h"`, enable the `clock` tool, and omit `reasoning.effort` or set it to null. Tool results and mid-turn instructions keep the existing deadline. A new user turn after a final answer starts another 24 hours.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaExperimentalReasoningParam(
            global::tryAGI.OpenAI.BetaPersistentReasoningParam? persistent)
        {
            this.Persistent = persistent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaExperimentalReasoningParam" /> class.
        /// </summary>
        public BetaExperimentalReasoningParam()
        {
        }

    }
}