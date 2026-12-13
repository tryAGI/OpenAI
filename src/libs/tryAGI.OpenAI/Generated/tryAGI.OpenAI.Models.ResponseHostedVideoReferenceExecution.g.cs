
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// Default Value: server
    /// </summary>
    public enum ResponseHostedVideoReferenceExecution
    {
        /// <summary>
        ///
        /// </summary>
        Server,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ResponseHostedVideoReferenceExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseHostedVideoReferenceExecution value)
        {
            return value switch
            {
                ResponseHostedVideoReferenceExecution.Server => "server",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseHostedVideoReferenceExecution? ToEnum(string value)
        {
            return value switch
            {
                "server" => ResponseHostedVideoReferenceExecution.Server,
                _ => null,
            };
        }
    }
}