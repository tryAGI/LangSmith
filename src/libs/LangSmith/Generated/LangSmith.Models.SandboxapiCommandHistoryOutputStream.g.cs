
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum SandboxapiCommandHistoryOutputStream
    {
        /// <summary>
        ///
        /// </summary>
        CommandHistoryOutputStreamStderr,
        /// <summary>
        ///
        /// </summary>
        CommandHistoryOutputStreamStdout,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxapiCommandHistoryOutputStreamExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxapiCommandHistoryOutputStream value)
        {
            return value switch
            {
                SandboxapiCommandHistoryOutputStream.CommandHistoryOutputStreamStderr => "STDERR",
                SandboxapiCommandHistoryOutputStream.CommandHistoryOutputStreamStdout => "STDOUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxapiCommandHistoryOutputStream? ToEnum(string value)
        {
            return value switch
            {
                "STDERR" => SandboxapiCommandHistoryOutputStream.CommandHistoryOutputStreamStderr,
                "STDOUT" => SandboxapiCommandHistoryOutputStream.CommandHistoryOutputStreamStdout,
                _ => null,
            };
        }
    }
}