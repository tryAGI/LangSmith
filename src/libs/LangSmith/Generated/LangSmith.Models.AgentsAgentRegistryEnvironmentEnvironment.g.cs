
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsAgentRegistryEnvironmentEnvironment
    {
        /// <summary>
        ///
        /// </summary>
        Development,
        /// <summary>
        ///
        /// </summary>
        Local,
        /// <summary>
        ///
        /// </summary>
        Production,
        /// <summary>
        ///
        /// </summary>
        Staging,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsAgentRegistryEnvironmentEnvironmentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsAgentRegistryEnvironmentEnvironment value)
        {
            return value switch
            {
                AgentsAgentRegistryEnvironmentEnvironment.Development => "development",
                AgentsAgentRegistryEnvironmentEnvironment.Local => "local",
                AgentsAgentRegistryEnvironmentEnvironment.Production => "production",
                AgentsAgentRegistryEnvironmentEnvironment.Staging => "staging",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsAgentRegistryEnvironmentEnvironment? ToEnum(string value)
        {
            return value switch
            {
                "development" => AgentsAgentRegistryEnvironmentEnvironment.Development,
                "local" => AgentsAgentRegistryEnvironmentEnvironment.Local,
                "production" => AgentsAgentRegistryEnvironmentEnvironment.Production,
                "staging" => AgentsAgentRegistryEnvironmentEnvironment.Staging,
                _ => null,
            };
        }
    }
}