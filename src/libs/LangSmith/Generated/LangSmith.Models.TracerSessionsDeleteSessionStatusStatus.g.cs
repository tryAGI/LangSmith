
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// DELETED when the project is gone, including when it was already absent.<br/>
    /// FAILED when it was kept; description says why.
    /// </summary>
    public enum TracerSessionsDeleteSessionStatusStatus
    {
        /// <summary>
        ///
        /// </summary>
        Deleted,
        /// <summary>
        ///
        /// </summary>
        Failed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TracerSessionsDeleteSessionStatusStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TracerSessionsDeleteSessionStatusStatus value)
        {
            return value switch
            {
                TracerSessionsDeleteSessionStatusStatus.Deleted => "DELETED",
                TracerSessionsDeleteSessionStatusStatus.Failed => "FAILED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TracerSessionsDeleteSessionStatusStatus? ToEnum(string value)
        {
            return value switch
            {
                "DELETED" => TracerSessionsDeleteSessionStatusStatus.Deleted,
                "FAILED" => TracerSessionsDeleteSessionStatusStatus.Failed,
                _ => null,
            };
        }
    }
}