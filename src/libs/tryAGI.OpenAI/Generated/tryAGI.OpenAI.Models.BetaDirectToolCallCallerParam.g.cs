
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaDirectToolCallCallerParam
    {
        /// <summary>
        /// The caller type. Always `direct`.<br/>
        /// Default Value: direct
        /// </summary>
        /// <default>"direct"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "direct";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDirectToolCallCallerParam" /> class.
        /// </summary>
        /// <param name="type">
        /// The caller type. Always `direct`.<br/>
        /// Default Value: direct
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaDirectToolCallCallerParam(
            string type = "direct")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDirectToolCallCallerParam" /> class.
        /// </summary>
        public BetaDirectToolCallCallerParam()
        {
        }

    }
}