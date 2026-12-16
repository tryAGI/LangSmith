
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Required for sandbox and computer_environment: thread isolates each thread;<br/>
    /// agent shares one computer across threads.<br/>
    /// Example: thread
    /// </summary>
    public enum AgentsSandboxConfigScope
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        /// thread isolates each thread;
        /// </summary>
        Thread,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsSandboxConfigScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsSandboxConfigScope value)
        {
            return value switch
            {
                AgentsSandboxConfigScope.Agent => "agent",
                AgentsSandboxConfigScope.Thread => "thread",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsSandboxConfigScope? ToEnum(string value)
        {
            return value switch
            {
                "agent" => AgentsSandboxConfigScope.Agent,
                "thread" => AgentsSandboxConfigScope.Thread,
                _ => null,
            };
        }
    }
}