
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum GetFleetThreadsIncludeItem
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        ///
        /// </summary>
        LastMessage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetFleetThreadsIncludeItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetFleetThreadsIncludeItem value)
        {
            return value switch
            {
                GetFleetThreadsIncludeItem.Agent => "agent",
                GetFleetThreadsIncludeItem.LastMessage => "last_message",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetFleetThreadsIncludeItem? ToEnum(string value)
        {
            return value switch
            {
                "agent" => GetFleetThreadsIncludeItem.Agent,
                "last_message" => GetFleetThreadsIncludeItem.LastMessage,
                _ => null,
            };
        }
    }
}