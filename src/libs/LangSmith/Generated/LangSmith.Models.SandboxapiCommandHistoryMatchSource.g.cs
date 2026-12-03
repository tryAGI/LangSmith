
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum SandboxapiCommandHistoryMatchSource
    {
        /// <summary>
        ///
        /// </summary>
        CommandHistoryMatchCommand,
        /// <summary>
        ///
        /// </summary>
        CommandHistoryMatchStderr,
        /// <summary>
        ///
        /// </summary>
        CommandHistoryMatchStdout,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxapiCommandHistoryMatchSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxapiCommandHistoryMatchSource value)
        {
            return value switch
            {
                SandboxapiCommandHistoryMatchSource.CommandHistoryMatchCommand => "COMMAND",
                SandboxapiCommandHistoryMatchSource.CommandHistoryMatchStderr => "STDERR",
                SandboxapiCommandHistoryMatchSource.CommandHistoryMatchStdout => "STDOUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxapiCommandHistoryMatchSource? ToEnum(string value)
        {
            return value switch
            {
                "COMMAND" => SandboxapiCommandHistoryMatchSource.CommandHistoryMatchCommand,
                "STDERR" => SandboxapiCommandHistoryMatchSource.CommandHistoryMatchStderr,
                "STDOUT" => SandboxapiCommandHistoryMatchSource.CommandHistoryMatchStdout,
                _ => null,
            };
        }
    }
}