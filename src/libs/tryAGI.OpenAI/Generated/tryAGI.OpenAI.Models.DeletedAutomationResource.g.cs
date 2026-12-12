
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeletedAutomationResource
    {
        /// <summary>
        /// The deleted automation ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Always `agent.automation.deleted`.<br/>
        /// Default Value: agent.automation.deleted
        /// </summary>
        /// <default>"agent.automation.deleted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string Object { get; set; } = "agent.automation.deleted";

        /// <summary>
        /// Always true.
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
        /// Initializes a new instance of the <see cref="DeletedAutomationResource" /> class.
        /// </summary>
        /// <param name="id">
        /// The deleted automation ID.
        /// </param>
        /// <param name="deleted">
        /// Always true.
        /// </param>
        /// <param name="object">
        /// Always `agent.automation.deleted`.<br/>
        /// Default Value: agent.automation.deleted
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeletedAutomationResource(
            string id,
            bool deleted,
            string @object = "agent.automation.deleted")
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Object = @object;
            this.Deleted = deleted;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletedAutomationResource" /> class.
        /// </summary>
        public DeletedAutomationResource()
        {
        }

    }
}