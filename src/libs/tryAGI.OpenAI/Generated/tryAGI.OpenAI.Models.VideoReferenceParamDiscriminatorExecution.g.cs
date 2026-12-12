
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum VideoReferenceParamDiscriminatorExecution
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
    public static class VideoReferenceParamDiscriminatorExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VideoReferenceParamDiscriminatorExecution value)
        {
            return value switch
            {
                VideoReferenceParamDiscriminatorExecution.Client => "client",
                VideoReferenceParamDiscriminatorExecution.Server => "server",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VideoReferenceParamDiscriminatorExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => VideoReferenceParamDiscriminatorExecution.Client,
                "server" => VideoReferenceParamDiscriminatorExecution.Server,
                _ => null,
            };
        }
    }
}