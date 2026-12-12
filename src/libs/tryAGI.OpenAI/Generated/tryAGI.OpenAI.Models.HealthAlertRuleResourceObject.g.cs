
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: health.alert_rule
    /// </summary>
    public enum HealthAlertRuleResourceObject
    {
        /// <summary>
        ///
        /// </summary>
        HealthAlertRule,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class HealthAlertRuleResourceObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this HealthAlertRuleResourceObject value)
        {
            return value switch
            {
                HealthAlertRuleResourceObject.HealthAlertRule => "health.alert_rule",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static HealthAlertRuleResourceObject? ToEnum(string value)
        {
            return value switch
            {
                "health.alert_rule" => HealthAlertRuleResourceObject.HealthAlertRule,
                _ => null,
            };
        }
    }
}