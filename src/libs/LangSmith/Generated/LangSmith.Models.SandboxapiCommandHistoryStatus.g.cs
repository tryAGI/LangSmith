
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum SandboxapiCommandHistoryStatus
    {
        /// <summary>
        ///
        /// </summary>
        CommandHistoryStatusFailed,
        /// <summary>
        ///
        /// </summary>
        CommandHistoryStatusRunning,
        /// <summary>
        ///
        /// </summary>
        CommandHistoryStatusSucceeded,
        /// <summary>
        ///
        /// </summary>
        CommandHistoryStatusUnknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxapiCommandHistoryStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxapiCommandHistoryStatus value)
        {
            return value switch
            {
                SandboxapiCommandHistoryStatus.CommandHistoryStatusFailed => "FAILED",
                SandboxapiCommandHistoryStatus.CommandHistoryStatusRunning => "RUNNING",
                SandboxapiCommandHistoryStatus.CommandHistoryStatusSucceeded => "SUCCEEDED",
                SandboxapiCommandHistoryStatus.CommandHistoryStatusUnknown => "UNKNOWN",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxapiCommandHistoryStatus? ToEnum(string value)
        {
            return value switch
            {
                "FAILED" => SandboxapiCommandHistoryStatus.CommandHistoryStatusFailed,
                "RUNNING" => SandboxapiCommandHistoryStatus.CommandHistoryStatusRunning,
                "SUCCEEDED" => SandboxapiCommandHistoryStatus.CommandHistoryStatusSucceeded,
                "UNKNOWN" => SandboxapiCommandHistoryStatus.CommandHistoryStatusUnknown,
                _ => null,
            };
        }
    }
}