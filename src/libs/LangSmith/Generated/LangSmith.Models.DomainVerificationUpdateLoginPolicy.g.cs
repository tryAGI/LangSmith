
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum DomainVerificationUpdateLoginPolicy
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
    public static class DomainVerificationUpdateLoginPolicyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DomainVerificationUpdateLoginPolicy value)
        {
            return value switch
            {
                DomainVerificationUpdateLoginPolicy.Block => "block",
                DomainVerificationUpdateLoginPolicy.Off => "off",
                DomainVerificationUpdateLoginPolicy.RequireSso => "require_sso",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DomainVerificationUpdateLoginPolicy? ToEnum(string value)
        {
            return value switch
            {
                "block" => DomainVerificationUpdateLoginPolicy.Block,
                "off" => DomainVerificationUpdateLoginPolicy.Off,
                "require_sso" => DomainVerificationUpdateLoginPolicy.RequireSso,
                _ => null,
            };
        }
    }
}