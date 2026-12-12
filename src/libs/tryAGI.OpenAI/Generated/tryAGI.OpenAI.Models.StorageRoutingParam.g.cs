
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Routing for customer-hosted PSP storage.
    /// </summary>
    public sealed partial class StorageRoutingParam
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("routing_key")]
        public string? RoutingKey { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StorageRoutingParam" /> class.
        /// </summary>
        /// <param name="routingKey"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StorageRoutingParam(
            string? routingKey)
        {
            this.RoutingKey = routingKey;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StorageRoutingParam" /> class.
        /// </summary>
        public StorageRoutingParam()
        {
        }

    }
}