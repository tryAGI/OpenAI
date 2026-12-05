
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum HealthAlertObject
    {
        /// <summary>
        ///
        /// </summary>
        HealthAlert,
        /// <summary>
        ///
        /// </summary>
        ServiceHealthAlert,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class HealthAlertObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this HealthAlertObject value)
        {
            return value switch
            {
                HealthAlertObject.HealthAlert => "health.alert",
                HealthAlertObject.ServiceHealthAlert => "service_health.alert",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static HealthAlertObject? ToEnum(string value)
        {
            return value switch
            {
                "health.alert" => HealthAlertObject.HealthAlert,
                "service_health.alert" => HealthAlertObject.ServiceHealthAlert,
                _ => null,
            };
        }
    }
}