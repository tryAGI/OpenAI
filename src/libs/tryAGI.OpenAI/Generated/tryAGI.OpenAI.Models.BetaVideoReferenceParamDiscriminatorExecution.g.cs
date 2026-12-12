
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaVideoReferenceParamDiscriminatorExecution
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
    public static class BetaVideoReferenceParamDiscriminatorExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaVideoReferenceParamDiscriminatorExecution value)
        {
            return value switch
            {
                BetaVideoReferenceParamDiscriminatorExecution.Client => "client",
                BetaVideoReferenceParamDiscriminatorExecution.Server => "server",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaVideoReferenceParamDiscriminatorExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => BetaVideoReferenceParamDiscriminatorExecution.Client,
                "server" => BetaVideoReferenceParamDiscriminatorExecution.Server,
                _ => null,
            };
        }
    }
}