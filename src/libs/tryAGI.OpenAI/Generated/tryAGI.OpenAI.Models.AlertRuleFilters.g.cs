
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AlertRuleFilters
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> ProjectIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("models")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Models { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_tiers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ServiceTier2> ServiceTiers { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("observability_tags")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> ObservabilityTags { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertRuleFilters" /> class.
        /// </summary>
        /// <param name="projectIds"></param>
        /// <param name="models"></param>
        /// <param name="serviceTiers"></param>
        /// <param name="observabilityTags"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AlertRuleFilters(
            global::System.Collections.Generic.IList<string> projectIds,
            global::System.Collections.Generic.IList<string> models,
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.ServiceTier2> serviceTiers,
            global::System.Collections.Generic.IList<string> observabilityTags)
        {
            this.ProjectIds = projectIds ?? throw new global::System.ArgumentNullException(nameof(projectIds));
            this.Models = models ?? throw new global::System.ArgumentNullException(nameof(models));
            this.ServiceTiers = serviceTiers ?? throw new global::System.ArgumentNullException(nameof(serviceTiers));
            this.ObservabilityTags = observabilityTags ?? throw new global::System.ArgumentNullException(nameof(observabilityTags));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertRuleFilters" /> class.
        /// </summary>
        public AlertRuleFilters()
        {
        }

    }
}