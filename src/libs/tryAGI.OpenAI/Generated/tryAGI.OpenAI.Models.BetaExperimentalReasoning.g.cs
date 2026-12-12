
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaExperimentalReasoning
    {
        /// <summary>
        /// The active deadline setting is `"24h"`. The latest `reasoning_deadline` item in the conversation gives the exact UTC cutoff.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("persistent")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.BetaPersistentReasoning Persistent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaExperimentalReasoning" /> class.
        /// </summary>
        /// <param name="persistent">
        /// The active deadline setting is `"24h"`. The latest `reasoning_deadline` item in the conversation gives the exact UTC cutoff.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaExperimentalReasoning(
            global::tryAGI.OpenAI.BetaPersistentReasoning persistent)
        {
            this.Persistent = persistent ?? throw new global::System.ArgumentNullException(nameof(persistent));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaExperimentalReasoning" /> class.
        /// </summary>
        public BetaExperimentalReasoning()
        {
        }

    }
}