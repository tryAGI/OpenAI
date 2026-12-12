
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The role of the message input. One of `user`, `system`, or `developer`.
    /// </summary>
    public enum InputMessageResourceRole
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
    public static class InputMessageResourceRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this InputMessageResourceRole value)
        {
            return value switch
            {
                InputMessageResourceRole.Developer => "developer",
                InputMessageResourceRole.System => "system",
                InputMessageResourceRole.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static InputMessageResourceRole? ToEnum(string value)
        {
            return value switch
            {
                "developer" => InputMessageResourceRole.Developer,
                "system" => InputMessageResourceRole.System,
                "user" => InputMessageResourceRole.User,
                _ => null,
            };
        }
    }
}