
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaReasoningInputTransformation
    {
        /// <summary>
        /// Default Value: reasoning
        /// </summary>
        /// <default>"reasoning"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "reasoning";

        /// <summary>
        /// The original reasoning item ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Default Value: removed
        /// </summary>
        /// <default>"removed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        public string Action { get; set; } = "removed";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.BetaInputRemovalReasonJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::tryAGI.OpenAI.BetaInputRemovalReason Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReasoningInputTransformation" /> class.
        /// </summary>
        /// <param name="id">
        /// The original reasoning item ID.
        /// </param>
        /// <param name="reason"></param>
        /// <param name="type">
        /// Default Value: reasoning
        /// </param>
        /// <param name="action">
        /// Default Value: removed
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaReasoningInputTransformation(
            string id,
            global::tryAGI.OpenAI.BetaInputRemovalReason reason,
            string type = "reasoning",
            string action = "removed")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Action = action;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaReasoningInputTransformation" /> class.
        /// </summary>
        public BetaReasoningInputTransformation()
        {
        }

    }
}