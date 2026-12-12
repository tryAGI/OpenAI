
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeletedHealthAlertRuleResource
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Default Value: health.alert_rule.deleted
        /// </summary>
        /// <default>global::tryAGI.OpenAI.DeletedHealthAlertRuleResourceObject.HealthAlertRuleDeleted</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.DeletedHealthAlertRuleResourceObjectJsonConverter))]
        public global::tryAGI.OpenAI.DeletedHealthAlertRuleResourceObject Object { get; set; } = global::tryAGI.OpenAI.DeletedHealthAlertRuleResourceObject.HealthAlertRuleDeleted;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deleted")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Deleted { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletedHealthAlertRuleResource" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="deleted"></param>
        /// <param name="object">
        /// Default Value: health.alert_rule.deleted
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeletedHealthAlertRuleResource(
            string id,
            bool deleted,
            global::tryAGI.OpenAI.DeletedHealthAlertRuleResourceObject @object = global::tryAGI.OpenAI.DeletedHealthAlertRuleResourceObject.HealthAlertRuleDeleted)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Object = @object;
            this.Deleted = deleted;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletedHealthAlertRuleResource" /> class.
        /// </summary>
        public DeletedHealthAlertRuleResource()
        {
        }

    }
}