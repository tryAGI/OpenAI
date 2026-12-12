
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// A screenshot action.
    /// </summary>
    public sealed partial class BetaScreenshotParam
    {
        /// <summary>
        /// Specifies the event type. For a screenshot action, this property is always set to `screenshot`.<br/>
        /// Default Value: screenshot
        /// </summary>
        /// <default>"screenshot"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "screenshot";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaScreenshotParam" /> class.
        /// </summary>
        /// <param name="type">
        /// Specifies the event type. For a screenshot action, this property is always set to `screenshot`.<br/>
        /// Default Value: screenshot
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaScreenshotParam(
            string type = "screenshot")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaScreenshotParam" /> class.
        /// </summary>
        public BetaScreenshotParam()
        {
        }

    }
}