
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseVideoReadCallOutputExecution
    {
        /// <summary>
        ///
        /// </summary>
        Client,
        /// <summary>
        ///
        /// </summary>
        Server,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseVideoReadCallOutputExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseVideoReadCallOutputExecution value)
        {
            return value switch
            {
                ResponseVideoReadCallOutputExecution.Client => "client",
                ResponseVideoReadCallOutputExecution.Server => "server",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseVideoReadCallOutputExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => ResponseVideoReadCallOutputExecution.Client,
                "server" => ResponseVideoReadCallOutputExecution.Server,
                _ => null,
            };
        }
    }
}