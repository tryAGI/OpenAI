
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum TransitionType
    {
        /// <summary>
        ///
        /// </summary>
        Resolved,
        /// <summary>
        ///
        /// </summary>
        Triggered,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TransitionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TransitionType value)
        {
            return value switch
            {
                TransitionType.Resolved => "resolved",
                TransitionType.Triggered => "triggered",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TransitionType? ToEnum(string value)
        {
            return value switch
            {
                "resolved" => TransitionType.Resolved,
                "triggered" => TransitionType.Triggered,
                _ => null,
            };
        }
    }
}