
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomEndpointProviderResponse
    {
        /// <summary>
        /// Default Value: custom_endpoint
        /// </summary>
        /// <default>global::tryAGI.OpenAI.CustomEndpointProviderResponseType.CustomEndpoint</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::tryAGI.OpenAI.JsonConverters.CustomEndpointProviderResponseTypeJsonConverter))]
        public global::tryAGI.OpenAI.CustomEndpointProviderResponseType Type { get; set; } = global::tryAGI.OpenAI.CustomEndpointProviderResponseType.CustomEndpoint;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EndpointUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("signing_secret_hint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SigningSecretHint { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomEndpointProviderResponse" /> class.
        /// </summary>
        /// <param name="endpointUrl"></param>
        /// <param name="signingSecretHint"></param>
        /// <param name="type">
        /// Default Value: custom_endpoint
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomEndpointProviderResponse(
            string endpointUrl,
            string signingSecretHint,
            global::tryAGI.OpenAI.CustomEndpointProviderResponseType type = global::tryAGI.OpenAI.CustomEndpointProviderResponseType.CustomEndpoint)
        {
            this.Type = type;
            this.EndpointUrl = endpointUrl ?? throw new global::System.ArgumentNullException(nameof(endpointUrl));
            this.SigningSecretHint = signingSecretHint ?? throw new global::System.ArgumentNullException(nameof(signingSecretHint));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomEndpointProviderResponse" /> class.
        /// </summary>
        public CustomEndpointProviderResponse()
        {
        }

    }
}