
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseVideoReadToolExecution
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
    public static class ResponseVideoReadToolExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseVideoReadToolExecution value)
        {
            return value switch
            {
                ResponseVideoReadToolExecution.Client => "client",
                ResponseVideoReadToolExecution.Server => "server",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseVideoReadToolExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => ResponseVideoReadToolExecution.Client,
                "server" => ResponseVideoReadToolExecution.Server,
                _ => null,
            };
        }
    }
}