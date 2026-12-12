
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The type of the message input. Always set to `message`.
    /// </summary>
    public enum BetaInputMessageResourceType
    {
        /// <summary>
        ///
        /// </summary>
        Message,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaInputMessageResourceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaInputMessageResourceType value)
        {
            return value switch
            {
                BetaInputMessageResourceType.Message => "message",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaInputMessageResourceType? ToEnum(string value)
        {
            return value switch
            {
                "message" => BetaInputMessageResourceType.Message,
                _ => null,
            };
        }
    }
}