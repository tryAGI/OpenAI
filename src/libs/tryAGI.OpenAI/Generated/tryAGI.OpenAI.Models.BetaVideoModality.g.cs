
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaVideoModality
    {
        /// <summary>
        ///
        /// </summary>
        Audio,
        /// <summary>
        ///
        /// </summary>
        Frames,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaVideoModalityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaVideoModality value)
        {
            return value switch
            {
                BetaVideoModality.Audio => "audio",
                BetaVideoModality.Frames => "frames",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaVideoModality? ToEnum(string value)
        {
            return value switch
            {
                "audio" => BetaVideoModality.Audio,
                "frames" => BetaVideoModality.Frames,
                _ => null,
            };
        }
    }
}