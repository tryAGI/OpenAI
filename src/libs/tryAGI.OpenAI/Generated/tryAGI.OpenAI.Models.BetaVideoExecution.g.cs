
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaVideoExecution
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
    public static class BetaVideoExecutionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaVideoExecution value)
        {
            return value switch
            {
                BetaVideoExecution.Client => "client",
                BetaVideoExecution.Server => "server",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaVideoExecution? ToEnum(string value)
        {
            return value switch
            {
                "client" => BetaVideoExecution.Client,
                "server" => BetaVideoExecution.Server,
                _ => null,
            };
        }
    }
}