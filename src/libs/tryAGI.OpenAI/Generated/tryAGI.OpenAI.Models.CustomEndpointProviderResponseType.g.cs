
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: custom_endpoint
    /// </summary>
    public enum CustomEndpointProviderResponseType
    {
        /// <summary>
        ///
        /// </summary>
        CustomEndpoint,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomEndpointProviderResponseTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomEndpointProviderResponseType value)
        {
            return value switch
            {
                CustomEndpointProviderResponseType.CustomEndpoint => "custom_endpoint",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomEndpointProviderResponseType? ToEnum(string value)
        {
            return value switch
            {
                "custom_endpoint" => CustomEndpointProviderResponseType.CustomEndpoint,
                _ => null,
            };
        }
    }
}