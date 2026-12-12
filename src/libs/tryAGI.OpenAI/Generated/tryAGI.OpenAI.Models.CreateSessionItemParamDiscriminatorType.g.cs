
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateSessionItemParamDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        FunctionCall,
        /// <summary>
        ///
        /// </summary>
        FunctionCallOutput,
        /// <summary>
        ///
        /// </summary>
        Message,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateSessionItemParamDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSessionItemParamDiscriminatorType value)
        {
            return value switch
            {
                CreateSessionItemParamDiscriminatorType.FunctionCall => "function_call",
                CreateSessionItemParamDiscriminatorType.FunctionCallOutput => "function_call_output",
                CreateSessionItemParamDiscriminatorType.Message => "message",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSessionItemParamDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "function_call" => CreateSessionItemParamDiscriminatorType.FunctionCall,
                "function_call_output" => CreateSessionItemParamDiscriminatorType.FunctionCallOutput,
                "message" => CreateSessionItemParamDiscriminatorType.Message,
                _ => null,
            };
        }
    }
}