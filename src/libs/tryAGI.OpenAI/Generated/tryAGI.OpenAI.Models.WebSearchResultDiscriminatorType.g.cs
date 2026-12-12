
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    ///
    /// </summary>
    public enum WebSearchResultDiscriminatorType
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
    public static class WebSearchResultDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WebSearchResultDiscriminatorType value)
        {
            return value switch
            {
                WebSearchResultDiscriminatorType.ImageResult => "image_result",
                WebSearchResultDiscriminatorType.TextResult => "text_result",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WebSearchResultDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "image_result" => WebSearchResultDiscriminatorType.ImageResult,
                "text_result" => WebSearchResultDiscriminatorType.TextResult,
                _ => null,
            };
        }
    }
}