
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum SandboxapiCommandHistoryTransport
    {
        /// <summary>
        ///
        /// </summary>
        Http,
        /// <summary>
        ///
        /// </summary>
        Sse,
        /// <summary>
        ///
        /// </summary>
        Websocket,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxapiCommandHistoryTransportExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxapiCommandHistoryTransport value)
        {
            return value switch
            {
                SandboxapiCommandHistoryTransport.Http => "HTTP",
                SandboxapiCommandHistoryTransport.Sse => "SSE",
                SandboxapiCommandHistoryTransport.Websocket => "WEBSOCKET",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxapiCommandHistoryTransport? ToEnum(string value)
        {
            return value switch
            {
                "HTTP" => SandboxapiCommandHistoryTransport.Http,
                "SSE" => SandboxapiCommandHistoryTransport.Sse,
                "WEBSOCKET" => SandboxapiCommandHistoryTransport.Websocket,
                _ => null,
            };
        }
    }
}