
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutomationInvocationSourceResourceManual
    {
        /// <summary>
        /// The type of the object. Always `manual`.<br/>
        /// Default Value: manual
        /// </summary>
        /// <default>"manual"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "manual";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationInvocationSourceResourceManual" /> class.
        /// </summary>
        /// <param name="type">
        /// The type of the object. Always `manual`.<br/>
        /// Default Value: manual
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutomationInvocationSourceResourceManual(
            string type = "manual")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutomationInvocationSourceResourceManual" /> class.
        /// </summary>
        public AutomationInvocationSourceResourceManual()
        {
        }

    }
}