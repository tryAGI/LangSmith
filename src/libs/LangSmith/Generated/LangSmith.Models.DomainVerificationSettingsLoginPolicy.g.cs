
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum DomainVerificationSettingsLoginPolicy
    {
        /// <summary>
        ///
        /// </summary>
        Block,
        /// <summary>
        ///
        /// </summary>
        Off,
        /// <summary>
        ///
        /// </summary>
        RequireSso,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DomainVerificationSettingsLoginPolicyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DomainVerificationSettingsLoginPolicy value)
        {
            return value switch
            {
                DomainVerificationSettingsLoginPolicy.Block => "block",
                DomainVerificationSettingsLoginPolicy.Off => "off",
                DomainVerificationSettingsLoginPolicy.RequireSso => "require_sso",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DomainVerificationSettingsLoginPolicy? ToEnum(string value)
        {
            return value switch
            {
                "block" => DomainVerificationSettingsLoginPolicy.Block,
                "off" => DomainVerificationSettingsLoginPolicy.Off,
                "require_sso" => DomainVerificationSettingsLoginPolicy.RequireSso,
                _ => null,
            };
        }
    }
}