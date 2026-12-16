
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Example: idle
    /// </summary>
    public enum ThreadsThreadSummaryStatus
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
    public static class ThreadsThreadSummaryStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ThreadsThreadSummaryStatus value)
        {
            return value switch
            {
                ThreadsThreadSummaryStatus.Busy => "busy",
                ThreadsThreadSummaryStatus.Error => "error",
                ThreadsThreadSummaryStatus.Idle => "idle",
                ThreadsThreadSummaryStatus.Interrupted => "interrupted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ThreadsThreadSummaryStatus? ToEnum(string value)
        {
            return value switch
            {
                "busy" => ThreadsThreadSummaryStatus.Busy,
                "error" => ThreadsThreadSummaryStatus.Error,
                "idle" => ThreadsThreadSummaryStatus.Idle,
                "interrupted" => ThreadsThreadSummaryStatus.Interrupted,
                _ => null,
            };
        }
    }
}