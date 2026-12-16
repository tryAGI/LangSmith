
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Defaults to state: no computer, files scoped to a thread. sandbox uses an<br/>
    /// isolated computer; computer_environment uses a workspace-managed environment.<br/>
    /// Example: sandbox
    /// </summary>
    public enum AgentsAgentBackendType
    {
        /// <summary>
        ///
        /// </summary>
        ComputerEnvironment,
        /// <summary>
        /// no computer, files scoped to a thread. sandbox uses an
        /// </summary>
        Sandbox,
        /// <summary>
        /// no computer, files scoped to a thread. sandbox uses an
        /// </summary>
        State,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsAgentBackendTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsAgentBackendType value)
        {
            return value switch
            {
                AgentsAgentBackendType.ComputerEnvironment => "computer_environment",
                AgentsAgentBackendType.Sandbox => "sandbox",
                AgentsAgentBackendType.State => "state",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsAgentBackendType? ToEnum(string value)
        {
            return value switch
            {
                "computer_environment" => AgentsAgentBackendType.ComputerEnvironment,
                "sandbox" => AgentsAgentBackendType.Sandbox,
                "state" => AgentsAgentBackendType.State,
                _ => null,
            };
        }
    }
}