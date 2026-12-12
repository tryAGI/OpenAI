
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: health.alert_rule.deleted
    /// </summary>
    public enum DeletedHealthAlertRuleResourceObject
    {
        /// <summary>
        ///
        /// </summary>
        HealthAlertRuleDeleted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeletedHealthAlertRuleResourceObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeletedHealthAlertRuleResourceObject value)
        {
            return value switch
            {
                DeletedHealthAlertRuleResourceObject.HealthAlertRuleDeleted => "health.alert_rule.deleted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeletedHealthAlertRuleResourceObject? ToEnum(string value)
        {
            return value switch
            {
                "health.alert_rule.deleted" => DeletedHealthAlertRuleResourceObject.HealthAlertRuleDeleted,
                _ => null,
            };
        }
    }
}