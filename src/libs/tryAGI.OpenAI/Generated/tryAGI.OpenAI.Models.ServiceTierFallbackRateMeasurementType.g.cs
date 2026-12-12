
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: service_tier_fallback_rate
    /// </summary>
    public enum ServiceTierFallbackRateMeasurementType
    {
        /// <summary>
        ///
        /// </summary>
        ServiceTierFallbackRate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ServiceTierFallbackRateMeasurementTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ServiceTierFallbackRateMeasurementType value)
        {
            return value switch
            {
                ServiceTierFallbackRateMeasurementType.ServiceTierFallbackRate => "service_tier_fallback_rate",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ServiceTierFallbackRateMeasurementType? ToEnum(string value)
        {
            return value switch
            {
                "service_tier_fallback_rate" => ServiceTierFallbackRateMeasurementType.ServiceTierFallbackRate,
                _ => null,
            };
        }
    }
}