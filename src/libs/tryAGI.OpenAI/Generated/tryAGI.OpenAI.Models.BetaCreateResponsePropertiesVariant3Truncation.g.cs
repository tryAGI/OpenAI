
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The truncation strategy to use for the model response.<br/>
    /// - `auto`: If the input to this Response exceeds<br/>
    ///   the model's context window size, the model will truncate the<br/>
    ///   response to fit the context window by dropping items from the beginning of the conversation.<br/>
    ///   On some models, trimming can begin earlier because the API subtracts the model's<br/>
    ///   maximum output allowance from its input limit, even if you set a lower `max_output_tokens`.<br/>
    /// - `disabled` (default): If the input size will exceed the context window<br/>
    ///   size for a model, the request will fail with a 400 error.<br/>
    /// Default Value: disabled
    /// </summary>
    public enum BetaCreateResponsePropertiesVariant3Truncation
    {
        /// <summary>
        /// If the input to this Response exceeds
        /// </summary>
        Auto,
        /// <summary>
        /// If the input size will exceed the context window
        /// </summary>
        Disabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaCreateResponsePropertiesVariant3TruncationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaCreateResponsePropertiesVariant3Truncation value)
        {
            return value switch
            {
                BetaCreateResponsePropertiesVariant3Truncation.Auto => "auto",
                BetaCreateResponsePropertiesVariant3Truncation.Disabled => "disabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaCreateResponsePropertiesVariant3Truncation? ToEnum(string value)
        {
            return value switch
            {
                "auto" => BetaCreateResponsePropertiesVariant3Truncation.Auto,
                "disabled" => BetaCreateResponsePropertiesVariant3Truncation.Disabled,
                _ => null,
            };
        }
    }
}