
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// The caller's access level on this agent.<br/>
    /// Example: write
    /// </summary>
    public enum AgentsAgentSummaryAccessLevel
    {
        /// <summary>
        ///
        /// </summary>
        Read,
        /// <summary>
        ///
        /// </summary>
        Run,
        /// <summary>
        ///
        /// </summary>
        Write,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsAgentSummaryAccessLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsAgentSummaryAccessLevel value)
        {
            return value switch
            {
                AgentsAgentSummaryAccessLevel.Read => "read",
                AgentsAgentSummaryAccessLevel.Run => "run",
                AgentsAgentSummaryAccessLevel.Write => "write",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsAgentSummaryAccessLevel? ToEnum(string value)
        {
            return value switch
            {
                "read" => AgentsAgentSummaryAccessLevel.Read,
                "run" => AgentsAgentSummaryAccessLevel.Run,
                "write" => AgentsAgentSummaryAccessLevel.Write,
                _ => null,
            };
        }
    }
}