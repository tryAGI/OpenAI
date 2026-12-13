
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseVideoMetadataCallOutputExecution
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
    public static class ResponseVideoMetadataCallOutputExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseVideoMetadataCallOutputExecution value)
        {
            return value switch
            {
                ResponseVideoMetadataCallOutputExecution.Client => "client",
                ResponseVideoMetadataCallOutputExecution.Server => "server",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseVideoMetadataCallOutputExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => ResponseVideoMetadataCallOutputExecution.Client,
                "server" => ResponseVideoMetadataCallOutputExecution.Server,
                _ => null,
            };
        }
    }
}