
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Example: ai
    /// </summary>
    public enum ThreadsThreadMessagePreviewType
    {
        /// <summary>
        ///
        /// </summary>
        Ai,
        /// <summary>
        ///
        /// </summary>
        Human,
        /// <summary>
        ///
        /// </summary>
        System,
        /// <summary>
        ///
        /// </summary>
        Tool,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ThreadsThreadMessagePreviewTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ThreadsThreadMessagePreviewType value)
        {
            return value switch
            {
                ThreadsThreadMessagePreviewType.Ai => "ai",
                ThreadsThreadMessagePreviewType.Human => "human",
                ThreadsThreadMessagePreviewType.System => "system",
                ThreadsThreadMessagePreviewType.Tool => "tool",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ThreadsThreadMessagePreviewType? ToEnum(string value)
        {
            return value switch
            {
                "ai" => ThreadsThreadMessagePreviewType.Ai,
                "human" => ThreadsThreadMessagePreviewType.Human,
                "system" => ThreadsThreadMessagePreviewType.System,
                "tool" => ThreadsThreadMessagePreviewType.Tool,
                _ => null,
            };
        }
    }
}