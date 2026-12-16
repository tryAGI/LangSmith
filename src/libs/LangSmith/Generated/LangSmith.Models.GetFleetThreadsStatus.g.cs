
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum GetFleetThreadsStatus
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
    public static class GetFleetThreadsStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetFleetThreadsStatus value)
        {
            return value switch
            {
                GetFleetThreadsStatus.Busy => "busy",
                GetFleetThreadsStatus.Error => "error",
                GetFleetThreadsStatus.Idle => "idle",
                GetFleetThreadsStatus.Interrupted => "interrupted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetFleetThreadsStatus? ToEnum(string value)
        {
            return value switch
            {
                "busy" => GetFleetThreadsStatus.Busy,
                "error" => GetFleetThreadsStatus.Error,
                "idle" => GetFleetThreadsStatus.Idle,
                "interrupted" => GetFleetThreadsStatus.Interrupted,
                _ => null,
            };
        }
    }
}