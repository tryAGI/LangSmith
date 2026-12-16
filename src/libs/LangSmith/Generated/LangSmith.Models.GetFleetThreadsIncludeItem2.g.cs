
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum GetFleetThreadsIncludeItem2
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetFleetThreadsIncludeItem2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetFleetThreadsIncludeItem2 value)
        {
            return value switch
            {
                GetFleetThreadsIncludeItem2.Agent => "agent",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetFleetThreadsIncludeItem2? ToEnum(string value)
        {
            return value switch
            {
                "agent" => GetFleetThreadsIncludeItem2.Agent,
                _ => null,
            };
        }
    }
}