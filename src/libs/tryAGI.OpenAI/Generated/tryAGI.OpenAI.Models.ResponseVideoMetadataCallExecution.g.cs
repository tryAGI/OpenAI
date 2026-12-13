
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum ResponseVideoMetadataCallExecution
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
    public static class ResponseVideoMetadataCallExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ResponseVideoMetadataCallExecution value)
        {
            return value switch
            {
                ResponseVideoMetadataCallExecution.Client => "client",
                ResponseVideoMetadataCallExecution.Server => "server",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ResponseVideoMetadataCallExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => ResponseVideoMetadataCallExecution.Client,
                "server" => ResponseVideoMetadataCallExecution.Server,
                _ => null,
            };
        }
    }
}