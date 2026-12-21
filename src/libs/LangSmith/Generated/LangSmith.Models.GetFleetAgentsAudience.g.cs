
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// Default Value: user
    /// </summary>
    public enum GetFleetAgentsAudience
    {
        /// <summary>
        /// resources:read-metadata` in addition to `fleet-agents:read`.
        /// </summary>
        Tenant,
        /// <summary>
        /// resources:read-metadata` in addition to `fleet-agents:read`.
        /// </summary>
        User,
        /// <summary>
        /// resources:read-metadata` in addition to `fleet-agents:read`.
        /// </summary>
        WorkspaceAdmin,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetFleetAgentsAudienceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetFleetAgentsAudience value)
        {
            return value switch
            {
                GetFleetAgentsAudience.Tenant => "tenant",
                GetFleetAgentsAudience.User => "user",
                GetFleetAgentsAudience.WorkspaceAdmin => "workspace_admin",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetFleetAgentsAudience? ToEnum(string value)
        {
            return value switch
            {
                "tenant" => GetFleetAgentsAudience.Tenant,
                "user" => GetFleetAgentsAudience.User,
                "workspace_admin" => GetFleetAgentsAudience.WorkspaceAdmin,
                _ => null,
            };
        }
    }
}