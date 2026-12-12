
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: custom_endpoint
    /// </summary>
    public enum CustomEndpointProviderParamsType
    {
        /// <summary>
        ///
        /// </summary>
        CustomEndpoint,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CustomEndpointProviderParamsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomEndpointProviderParamsType value)
        {
            return value switch
            {
                CustomEndpointProviderParamsType.CustomEndpoint => "custom_endpoint",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomEndpointProviderParamsType? ToEnum(string value)
        {
            return value switch
            {
                "custom_endpoint" => CustomEndpointProviderParamsType.CustomEndpoint,
                _ => null,
            };
        }
    }
}