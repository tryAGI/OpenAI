
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum SessionMessageParamDiscriminatorRole
    {
        /// <summary>
        ///
        /// </summary>
        Assistant,
        /// <summary>
        ///
        /// </summary>
        Developer,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SessionMessageParamDiscriminatorRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SessionMessageParamDiscriminatorRole value)
        {
            return value switch
            {
                SessionMessageParamDiscriminatorRole.Assistant => "assistant",
                SessionMessageParamDiscriminatorRole.Developer => "developer",
                SessionMessageParamDiscriminatorRole.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SessionMessageParamDiscriminatorRole? ToEnum(string value)
        {
            return value switch
            {
                "assistant" => SessionMessageParamDiscriminatorRole.Assistant,
                "developer" => SessionMessageParamDiscriminatorRole.Developer,
                "user" => SessionMessageParamDiscriminatorRole.User,
                _ => null,
            };
        }
    }
}