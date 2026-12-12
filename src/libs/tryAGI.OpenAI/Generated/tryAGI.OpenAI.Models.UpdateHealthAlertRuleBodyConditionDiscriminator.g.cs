
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateHealthAlertRuleBodyConditionDiscriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.UpdateHealthAlertRuleBodyConditionDiscriminatorTypeJsonConverter))]
        public global::tryAGI.OpenAI.UpdateHealthAlertRuleBodyConditionDiscriminatorType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateHealthAlertRuleBodyConditionDiscriminator" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateHealthAlertRuleBodyConditionDiscriminator(
            global::tryAGI.OpenAI.UpdateHealthAlertRuleBodyConditionDiscriminatorType? type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateHealthAlertRuleBodyConditionDiscriminator" /> class.
        /// </summary>
        public UpdateHealthAlertRuleBodyConditionDiscriminator()
        {
        }

    }
}