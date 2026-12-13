
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseVideoReadCallExecution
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
    public static class ResponseVideoReadCallExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseVideoReadCallExecution value)
        {
            return value switch
            {
                ResponseVideoReadCallExecution.Client => "client",
                ResponseVideoReadCallExecution.Server => "server",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseVideoReadCallExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => ResponseVideoReadCallExecution.Client,
                "server" => ResponseVideoReadCallExecution.Server,
                _ => null,
            };
        }
    }
}