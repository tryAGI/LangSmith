
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum SandboxapiCommandHistoryOutputCapture
    {
        /// <summary>
        ///
        /// </summary>
        CommandHistoryOutputComplete,
        /// <summary>
        ///
        /// </summary>
        CommandHistoryOutputNotCaptured,
        /// <summary>
        ///
        /// </summary>
        CommandHistoryOutputPartial,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxapiCommandHistoryOutputCaptureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxapiCommandHistoryOutputCapture value)
        {
            return value switch
            {
                SandboxapiCommandHistoryOutputCapture.CommandHistoryOutputComplete => "COMPLETE",
                SandboxapiCommandHistoryOutputCapture.CommandHistoryOutputNotCaptured => "NOT_CAPTURED",
                SandboxapiCommandHistoryOutputCapture.CommandHistoryOutputPartial => "PARTIAL",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxapiCommandHistoryOutputCapture? ToEnum(string value)
        {
            return value switch
            {
                "COMPLETE" => SandboxapiCommandHistoryOutputCapture.CommandHistoryOutputComplete,
                "NOT_CAPTURED" => SandboxapiCommandHistoryOutputCapture.CommandHistoryOutputNotCaptured,
                "PARTIAL" => SandboxapiCommandHistoryOutputCapture.CommandHistoryOutputPartial,
                _ => null,
            };
        }
    }
}