
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Represents a container created with /v1/containers.
    /// </summary>
    public sealed partial class ContainerReferenceResource
    {
        /// <summary>
        /// The environment type. Always `container_reference`.<br/>
        /// Default Value: container_reference
        /// </summary>
        /// <default>"container_reference"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "container_reference";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("container_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ContainerId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ContainerReferenceResource" /> class.
        /// </summary>
        /// <param name="containerId"></param>
        /// <param name="type">
        /// The environment type. Always `container_reference`.<br/>
        /// Default Value: container_reference
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ContainerReferenceResource(
            string containerId,
            string type = "container_reference")
        {
            this.Type = type;
            this.ContainerId = containerId ?? throw new global::System.ArgumentNullException(nameof(containerId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContainerReferenceResource" /> class.
        /// </summary>
        public ContainerReferenceResource()
        {
        }

        /// <summary>
        /// Creates a new <see cref="ContainerReferenceResource"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static ContainerReferenceResource FromContainerId(string containerId)
        {
            return new ContainerReferenceResource
            {
                ContainerId = containerId,
            };
        }

    }
}