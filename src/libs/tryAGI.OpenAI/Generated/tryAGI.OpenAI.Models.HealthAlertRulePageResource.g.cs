
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class HealthAlertRulePageResource
    {
        /// <summary>
        /// Default Value: page
        /// </summary>
        /// <default>global::tryAGI.OpenAI.HealthAlertRulePageResourceObject.Page</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.HealthAlertRulePageResourceObjectJsonConverter))]
        public global::tryAGI.OpenAI.HealthAlertRulePageResourceObject Object { get; set; } = global::tryAGI.OpenAI.HealthAlertRulePageResourceObject.Page;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::tryAGI.OpenAI.HealthAlertRuleResource> Data { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_more")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next")]
        public string? Next { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="HealthAlertRulePageResource" /> class.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="hasMore"></param>
        /// <param name="next"></param>
        /// <param name="object">
        /// Default Value: page
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public HealthAlertRulePageResource(
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.HealthAlertRuleResource> data,
            bool hasMore,
            string? next,
            global::tryAGI.OpenAI.HealthAlertRulePageResourceObject @object = global::tryAGI.OpenAI.HealthAlertRulePageResourceObject.Page)
        {
            this.Object = @object;
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.HasMore = hasMore;
            this.Next = next;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HealthAlertRulePageResource" /> class.
        /// </summary>
        public HealthAlertRulePageResource()
        {
        }

    }
}