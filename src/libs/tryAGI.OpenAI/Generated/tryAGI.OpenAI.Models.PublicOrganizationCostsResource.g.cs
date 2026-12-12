
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PublicOrganizationCostsResource
    {
        /// <summary>
        /// Default Value: page
        /// </summary>
        /// <default>global::tryAGI.OpenAI.PublicOrganizationCostsResourceObject.Page</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.PublicOrganizationCostsResourceObjectJsonConverter))]
        public global::tryAGI.OpenAI.PublicOrganizationCostsResourceObject Object { get; set; } = global::tryAGI.OpenAI.PublicOrganizationCostsResourceObject.Page;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::tryAGI.OpenAI.PublicOrganizationCostBucketModel> Data { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_more")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("next_page")]
        public string? NextPage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicOrganizationCostsResource" /> class.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="hasMore"></param>
        /// <param name="nextPage"></param>
        /// <param name="object">
        /// Default Value: page
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublicOrganizationCostsResource(
            global::System.Collections.Generic.IList<global::tryAGI.OpenAI.PublicOrganizationCostBucketModel> data,
            bool hasMore,
            string? nextPage,
            global::tryAGI.OpenAI.PublicOrganizationCostsResourceObject @object = global::tryAGI.OpenAI.PublicOrganizationCostsResourceObject.Page)
        {
            this.Object = @object;
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
            this.HasMore = hasMore;
            this.NextPage = nextPage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicOrganizationCostsResource" /> class.
        /// </summary>
        public PublicOrganizationCostsResource()
        {
        }

    }
}