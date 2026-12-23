
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsAgentTracingMode
    {
        /// <summary>
        ///
        /// </summary>
        AgentTracingModeDedicated,
        /// <summary>
        ///
        /// </summary>
        AgentTracingModeFleet,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsAgentTracingModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsAgentTracingMode value)
        {
            return value switch
            {
                AgentsAgentTracingMode.AgentTracingModeDedicated => "dedicated",
                AgentsAgentTracingMode.AgentTracingModeFleet => "fleet",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsAgentTracingMode? ToEnum(string value)
        {
            return value switch
            {
                "dedicated" => AgentsAgentTracingMode.AgentTracingModeDedicated,
                "fleet" => AgentsAgentTracingMode.AgentTracingModeFleet,
                _ => null,
            };
        }
    }
}