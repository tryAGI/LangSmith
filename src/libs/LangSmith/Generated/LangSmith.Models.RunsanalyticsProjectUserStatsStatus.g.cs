
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Whether statistics were returned: pending when none are available yet, or ready when<br/>
    /// they were returned. Ready statistics may still lag recent activity.<br/>
    /// Query again with the same activity window and filters to retrieve statistics that were pending.
    /// </summary>
    public enum RunsanalyticsProjectUserStatsStatus
    {
        /// <summary>
        /// pending when none are available yet, or ready when
        /// </summary>
        Pending,
        /// <summary>
        /// pending when none are available yet, or ready when
        /// </summary>
        Ready,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RunsanalyticsProjectUserStatsStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RunsanalyticsProjectUserStatsStatus value)
        {
            return value switch
            {
                RunsanalyticsProjectUserStatsStatus.Pending => "pending",
                RunsanalyticsProjectUserStatsStatus.Ready => "ready",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RunsanalyticsProjectUserStatsStatus? ToEnum(string value)
        {
            return value switch
            {
                "pending" => RunsanalyticsProjectUserStatsStatus.Pending,
                "ready" => RunsanalyticsProjectUserStatsStatus.Ready,
                _ => null,
            };
        }
    }
}