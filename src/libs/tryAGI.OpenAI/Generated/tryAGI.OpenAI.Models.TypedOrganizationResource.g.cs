
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TypedOrganizationResource
    {
        /// <summary>
        /// Default Value: organization
        /// </summary>
        /// <default>global::tryAGI.OpenAI.TypedOrganizationResourceObject.Organization</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.TypedOrganizationResourceObjectJsonConverter))]
        public global::tryAGI.OpenAI.TypedOrganizationResourceObject Object { get; set; } = global::tryAGI.OpenAI.TypedOrganizationResourceObject.Organization;

        /// <summary>
        /// The public organization ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("personal")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Personal { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TypedOrganizationResource" /> class.
        /// </summary>
        /// <param name="id">
        /// The public organization ID.
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="personal"></param>
        /// <param name="title"></param>
        /// <param name="name"></param>
        /// <param name="description"></param>
        /// <param name="object">
        /// Default Value: organization
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TypedOrganizationResource(
            string id,
            int createdAt,
            bool personal,
            string? title,
            string? name,
            string? description,
            global::tryAGI.OpenAI.TypedOrganizationResourceObject @object = global::tryAGI.OpenAI.TypedOrganizationResourceObject.Organization)
        {
            this.Object = @object;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.CreatedAt = createdAt;
            this.Title = title;
            this.Name = name;
            this.Description = description;
            this.Personal = personal;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TypedOrganizationResource" /> class.
        /// </summary>
        public TypedOrganizationResource()
        {
        }

    }
}