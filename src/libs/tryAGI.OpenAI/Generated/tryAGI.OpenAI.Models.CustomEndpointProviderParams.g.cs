
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomEndpointProviderParams
    {
        /// <summary>
        /// Default Value: custom_endpoint
        /// </summary>
        /// <default>global::tryAGI.OpenAI.CustomEndpointProviderParamsType.CustomEndpoint</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.CustomEndpointProviderParamsTypeJsonConverter))]
        public global::tryAGI.OpenAI.CustomEndpointProviderParamsType Type { get; set; } = global::tryAGI.OpenAI.CustomEndpointProviderParamsType.CustomEndpoint;

        /// <summary>
        /// The base URL for your storage endpoint. Use an absolute `https://` URL of up to 2,048 characters without credentials, a query string, or a fragment.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EndpointUrl { get; set; }

        /// <summary>
        /// Required for a global project. Defaults to the assigned geography for a regional project and must match it when supplied.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("geography")]
        public string? Geography { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomEndpointProviderParams" /> class.
        /// </summary>
        /// <param name="endpointUrl">
        /// The base URL for your storage endpoint. Use an absolute `https://` URL of up to 2,048 characters without credentials, a query string, or a fragment.
        /// </param>
        /// <param name="geography">
        /// Required for a global project. Defaults to the assigned geography for a regional project and must match it when supplied.
        /// </param>
        /// <param name="type">
        /// Default Value: custom_endpoint
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomEndpointProviderParams(
            string endpointUrl,
            string? geography,
            global::tryAGI.OpenAI.CustomEndpointProviderParamsType type = global::tryAGI.OpenAI.CustomEndpointProviderParamsType.CustomEndpoint)
        {
            this.Type = type;
            this.EndpointUrl = endpointUrl ?? throw new global::System.ArgumentNullException(nameof(endpointUrl));
            this.Geography = geography;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomEndpointProviderParams" /> class.
        /// </summary>
        public CustomEndpointProviderParams()
        {
        }

        /// <summary>
        /// Creates a new <see cref="CustomEndpointProviderParams"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static CustomEndpointProviderParams FromEndpointUrl(string endpointUrl)
        {
            return new CustomEndpointProviderParams
            {
                EndpointUrl = endpointUrl,
            };
        }

    }
}