
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The status of item. One of `in_progress`, `completed`, or<br/>
    /// `incomplete`. Populated when items are returned via API.
    /// </summary>
    public enum BetaInputMessageResourceStatus
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        Incomplete,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaInputMessageResourceStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaInputMessageResourceStatus value)
        {
            return value switch
            {
                BetaInputMessageResourceStatus.Completed => "completed",
                BetaInputMessageResourceStatus.InProgress => "in_progress",
                BetaInputMessageResourceStatus.Incomplete => "incomplete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaInputMessageResourceStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => BetaInputMessageResourceStatus.Completed,
                "in_progress" => BetaInputMessageResourceStatus.InProgress,
                "incomplete" => BetaInputMessageResourceStatus.Incomplete,
                _ => null,
            };
        }
    }
}