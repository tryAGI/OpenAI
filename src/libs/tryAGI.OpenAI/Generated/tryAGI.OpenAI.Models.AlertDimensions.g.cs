
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AlertDimensions
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        public string? ProjectId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_tier")]
        public string? ServiceTier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("observability_tag")]
        public string? ObservabilityTag { get; set; }

        /// <summary>
        /// Independently evaluated 4xx or 5xx code. Omitted for legacy aggregate snapshots and other alert types.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("http_status")]
        public int? HttpStatus { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertDimensions" /> class.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="model"></param>
        /// <param name="serviceTier"></param>
        /// <param name="observabilityTag"></param>
        /// <param name="httpStatus">
        /// Independently evaluated 4xx or 5xx code. Omitted for legacy aggregate snapshots and other alert types.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AlertDimensions(
            string? projectId,
            string? model,
            string? serviceTier,
            string? observabilityTag,
            int? httpStatus)
        {
            this.ProjectId = projectId;
            this.Model = model;
            this.ServiceTier = serviceTier;
            this.ObservabilityTag = observabilityTag;
            this.HttpStatus = httpStatus;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertDimensions" /> class.
        /// </summary>
        public AlertDimensions()
        {
        }

    }
}