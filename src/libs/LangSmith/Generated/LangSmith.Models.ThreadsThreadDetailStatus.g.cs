
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Example: idle
    /// </summary>
    public enum ThreadsThreadDetailStatus
    {
        /// <summary>
        ///
        /// </summary>
        Busy,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Idle,
        /// <summary>
        ///
        /// </summary>
        Interrupted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ThreadsThreadDetailStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ThreadsThreadDetailStatus value)
        {
            return value switch
            {
                ThreadsThreadDetailStatus.Busy => "busy",
                ThreadsThreadDetailStatus.Error => "error",
                ThreadsThreadDetailStatus.Idle => "idle",
                ThreadsThreadDetailStatus.Interrupted => "interrupted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ThreadsThreadDetailStatus? ToEnum(string value)
        {
            return value switch
            {
                "busy" => ThreadsThreadDetailStatus.Busy,
                "error" => ThreadsThreadDetailStatus.Error,
                "idle" => ThreadsThreadDetailStatus.Idle,
                "interrupted" => ThreadsThreadDetailStatus.Interrupted,
                _ => null,
            };
        }
    }
}