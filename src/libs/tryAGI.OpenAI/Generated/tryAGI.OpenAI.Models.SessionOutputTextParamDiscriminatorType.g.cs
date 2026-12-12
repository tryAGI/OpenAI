
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum SessionOutputTextParamDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        OutputText,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SessionOutputTextParamDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SessionOutputTextParamDiscriminatorType value)
        {
            return value switch
            {
                SessionOutputTextParamDiscriminatorType.OutputText => "output_text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SessionOutputTextParamDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "output_text" => SessionOutputTextParamDiscriminatorType.OutputText,
                _ => null,
            };
        }
    }
}