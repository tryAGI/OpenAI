
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: custom_endpoint
    /// </summary>
    public enum CreatedCustomEndpointProviderResponseType
    {
        /// <summary>
        ///
        /// </summary>
        CustomEndpoint,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreatedCustomEndpointProviderResponseTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreatedCustomEndpointProviderResponseType value)
        {
            return value switch
            {
                CreatedCustomEndpointProviderResponseType.CustomEndpoint => "custom_endpoint",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreatedCustomEndpointProviderResponseType? ToEnum(string value)
        {
            return value switch
            {
                "custom_endpoint" => CreatedCustomEndpointProviderResponseType.CustomEndpoint,
                _ => null,
            };
        }
    }
}