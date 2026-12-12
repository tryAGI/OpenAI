
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ApiKeySpendLimitEnforcementStatus
    {
        /// <summary>
        ///
        /// </summary>
        Enforcing,
        /// <summary>
        ///
        /// </summary>
        Inactive,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ApiKeySpendLimitEnforcementStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApiKeySpendLimitEnforcementStatus value)
        {
            return value switch
            {
                ApiKeySpendLimitEnforcementStatus.Enforcing => "enforcing",
                ApiKeySpendLimitEnforcementStatus.Inactive => "inactive",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApiKeySpendLimitEnforcementStatus? ToEnum(string value)
        {
            return value switch
            {
                "enforcing" => ApiKeySpendLimitEnforcementStatus.Enforcing,
                "inactive" => ApiKeySpendLimitEnforcementStatus.Inactive,
                _ => null,
            };
        }
    }
}