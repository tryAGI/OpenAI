
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum SessionInputTextParamDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        InputText,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SessionInputTextParamDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SessionInputTextParamDiscriminatorType value)
        {
            return value switch
            {
                SessionInputTextParamDiscriminatorType.InputText => "input_text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SessionInputTextParamDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "input_text" => SessionInputTextParamDiscriminatorType.InputText,
                _ => null,
            };
        }
    }
}