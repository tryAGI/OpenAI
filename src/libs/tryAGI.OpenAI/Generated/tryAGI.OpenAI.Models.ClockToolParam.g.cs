
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ClockToolParam
    {
        /// <summary>
        /// The tool type. Always `clock`.<br/>
        /// Default Value: clock
        /// </summary>
        /// <default>"clock"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "clock";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ClockToolParam" /> class.
        /// </summary>
        /// <param name="type">
        /// The tool type. Always `clock`.<br/>
        /// Default Value: clock
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ClockToolParam(
            string type = "clock")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClockToolParam" /> class.
        /// </summary>
        public ClockToolParam()
        {
        }

    }
}