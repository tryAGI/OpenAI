
#nullable enable

namespace tryAGI.OpenAI
{
    /// <summary>
    /// The status of item. One of `in_progress`, `completed`, or<br/>
    /// `incomplete`. Populated when items are returned via API.
    /// </summary>
    public enum InputMessageResourceStatus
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
    public static class InputMessageResourceStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this InputMessageResourceStatus value)
        {
            return value switch
            {
                InputMessageResourceStatus.Completed => "completed",
                InputMessageResourceStatus.InProgress => "in_progress",
                InputMessageResourceStatus.Incomplete => "incomplete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static InputMessageResourceStatus? ToEnum(string value)
        {
            return value switch
            {
                "completed" => InputMessageResourceStatus.Completed,
                "in_progress" => InputMessageResourceStatus.InProgress,
                "incomplete" => InputMessageResourceStatus.Incomplete,
                _ => null,
            };
        }
    }
}