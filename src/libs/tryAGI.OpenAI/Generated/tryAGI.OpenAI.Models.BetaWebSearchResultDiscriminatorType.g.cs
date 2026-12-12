
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaWebSearchResultDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        ImageResult,
        /// <summary>
        ///
        /// </summary>
        TextResult,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaWebSearchResultDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaWebSearchResultDiscriminatorType value)
        {
            return value switch
            {
                BetaWebSearchResultDiscriminatorType.ImageResult => "image_result",
                BetaWebSearchResultDiscriminatorType.TextResult => "text_result",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaWebSearchResultDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "image_result" => BetaWebSearchResultDiscriminatorType.ImageResult,
                "text_result" => BetaWebSearchResultDiscriminatorType.TextResult,
                _ => null,
            };
        }
    }
}