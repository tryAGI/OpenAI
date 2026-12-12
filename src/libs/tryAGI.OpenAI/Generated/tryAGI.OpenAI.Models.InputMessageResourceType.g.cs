
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The type of the message input. Always set to `message`.
    /// </summary>
    public enum InputMessageResourceType
    {
        /// <summary>
        ///
        /// </summary>
        Message,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class InputMessageResourceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this InputMessageResourceType value)
        {
            return value switch
            {
                InputMessageResourceType.Message => "message",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static InputMessageResourceType? ToEnum(string value)
        {
            return value switch
            {
                "message" => InputMessageResourceType.Message,
                _ => null,
            };
        }
    }
}