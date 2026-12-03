
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum SandboxapiCommandHistoryFiltersTransportItem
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
    public static class SandboxapiCommandHistoryFiltersTransportItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxapiCommandHistoryFiltersTransportItem value)
        {
            return value switch
            {
                SandboxapiCommandHistoryFiltersTransportItem.Http => "HTTP",
                SandboxapiCommandHistoryFiltersTransportItem.Sse => "SSE",
                SandboxapiCommandHistoryFiltersTransportItem.Websocket => "WEBSOCKET",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxapiCommandHistoryFiltersTransportItem? ToEnum(string value)
        {
            return value switch
            {
                "HTTP" => SandboxapiCommandHistoryFiltersTransportItem.Http,
                "SSE" => SandboxapiCommandHistoryFiltersTransportItem.Sse,
                "WEBSOCKET" => SandboxapiCommandHistoryFiltersTransportItem.Websocket,
                _ => null,
            };
        }
    }
}