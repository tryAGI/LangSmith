
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// What ends the account's life.<br/>
    /// key_managed: the account is deleted with its key.<br/>
    /// independent: the account is kept until it is deleted itself.<br/>
    /// agent_managed: the account belongs to one agent environment, holds no<br/>
    /// keys, and is changed and deleted only through that agent.
    /// </summary>
    public enum ServiceAccountLifecycle
    {
        /// <summary>
        ///
        /// </summary>
        AgentManaged,
        /// <summary>
        ///
        /// </summary>
        Independent,
        /// <summary>
        ///
        /// </summary>
        KeyManaged,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ServiceAccountLifecycleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ServiceAccountLifecycle value)
        {
            return value switch
            {
                ServiceAccountLifecycle.AgentManaged => "AGENT_MANAGED",
                ServiceAccountLifecycle.Independent => "INDEPENDENT",
                ServiceAccountLifecycle.KeyManaged => "KEY_MANAGED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ServiceAccountLifecycle? ToEnum(string value)
        {
            return value switch
            {
                "AGENT_MANAGED" => ServiceAccountLifecycle.AgentManaged,
                "INDEPENDENT" => ServiceAccountLifecycle.Independent,
                "KEY_MANAGED" => ServiceAccountLifecycle.KeyManaged,
                _ => null,
            };
        }
    }
}