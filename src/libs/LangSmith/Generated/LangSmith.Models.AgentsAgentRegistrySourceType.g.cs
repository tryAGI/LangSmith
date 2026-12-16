
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum AgentsAgentRegistrySourceType
    {
        /// <summary>
        ///
        /// </summary>
        External,
        /// <summary>
        ///
        /// </summary>
        Fleet,
        /// <summary>
        ///
        /// </summary>
        Lsd,
        /// <summary>
        ///
        /// </summary>
        Mda,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AgentsAgentRegistrySourceTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsAgentRegistrySourceType value)
        {
            return value switch
            {
                AgentsAgentRegistrySourceType.External => "external",
                AgentsAgentRegistrySourceType.Fleet => "fleet",
                AgentsAgentRegistrySourceType.Lsd => "lsd",
                AgentsAgentRegistrySourceType.Mda => "mda",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsAgentRegistrySourceType? ToEnum(string value)
        {
            return value switch
            {
                "external" => AgentsAgentRegistrySourceType.External,
                "fleet" => AgentsAgentRegistrySourceType.Fleet,
                "lsd" => AgentsAgentRegistrySourceType.Lsd,
                "mda" => AgentsAgentRegistrySourceType.Mda,
                _ => null,
            };
        }
    }
}