
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The role of the message input. One of `user`, `system`, or `developer`.
    /// </summary>
    public enum BetaInputMessageResourceRole
    {
        /// <summary>
        ///
        /// </summary>
        Developer,
        /// <summary>
        ///
        /// </summary>
        System,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaInputMessageResourceRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaInputMessageResourceRole value)
        {
            return value switch
            {
                BetaInputMessageResourceRole.Developer => "developer",
                BetaInputMessageResourceRole.System => "system",
                BetaInputMessageResourceRole.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaInputMessageResourceRole? ToEnum(string value)
        {
            return value switch
            {
                "developer" => BetaInputMessageResourceRole.Developer,
                "system" => BetaInputMessageResourceRole.System,
                "user" => BetaInputMessageResourceRole.User,
                _ => null,
            };
        }
    }
}