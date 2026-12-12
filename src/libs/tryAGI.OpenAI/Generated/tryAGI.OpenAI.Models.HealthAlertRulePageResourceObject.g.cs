
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: page
    /// </summary>
    public enum HealthAlertRulePageResourceObject
    {
        /// <summary>
        ///
        /// </summary>
        Page,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class HealthAlertRulePageResourceObjectExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this HealthAlertRulePageResourceObject value)
        {
            return value switch
            {
                HealthAlertRulePageResourceObject.Page => "page",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static HealthAlertRulePageResourceObject? ToEnum(string value)
        {
            return value switch
            {
                "page" => HealthAlertRulePageResourceObject.Page,
                _ => null,
            };
        }
    }
}