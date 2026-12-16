
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// The caller's access level on this agent.<br/>
    /// Example: write
    /// </summary>
    public enum LangchainComSmithFleetAgentsAgentAccessLevel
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
    public static class LangchainComSmithFleetAgentsAgentAccessLevelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LangchainComSmithFleetAgentsAgentAccessLevel value)
        {
            return value switch
            {
                LangchainComSmithFleetAgentsAgentAccessLevel.Read => "read",
                LangchainComSmithFleetAgentsAgentAccessLevel.Run => "run",
                LangchainComSmithFleetAgentsAgentAccessLevel.Write => "write",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LangchainComSmithFleetAgentsAgentAccessLevel? ToEnum(string value)
        {
            return value switch
            {
                "read" => LangchainComSmithFleetAgentsAgentAccessLevel.Read,
                "run" => LangchainComSmithFleetAgentsAgentAccessLevel.Run,
                "write" => LangchainComSmithFleetAgentsAgentAccessLevel.Write,
                _ => null,
            };
        }
    }
}