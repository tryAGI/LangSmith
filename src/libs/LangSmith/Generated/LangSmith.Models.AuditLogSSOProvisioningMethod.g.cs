
#nullable enable

namespace LangSmith
{
    /// <summary>
    /// How the user signed in: SAML SSO, an organization's OIDC SSO, or a self-hosted instance's OIDC SSO.
    /// </summary>
    public enum AuditLogSSOProvisioningMethod
    {
        /// <summary>
        ///
        /// </summary>
        Oidc,
        /// <summary>
        ///
        /// </summary>
        Saml,
        /// <summary>
        ///
        /// </summary>
        SelfHostedOidc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AuditLogSSOProvisioningMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AuditLogSSOProvisioningMethod value)
        {
            return value switch
            {
                AuditLogSSOProvisioningMethod.Oidc => "oidc",
                AuditLogSSOProvisioningMethod.Saml => "saml",
                AuditLogSSOProvisioningMethod.SelfHostedOidc => "self_hosted_oidc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AuditLogSSOProvisioningMethod? ToEnum(string value)
        {
            return value switch
            {
                "oidc" => AuditLogSSOProvisioningMethod.Oidc,
                "saml" => AuditLogSSOProvisioningMethod.Saml,
                "self_hosted_oidc" => AuditLogSSOProvisioningMethod.SelfHostedOidc,
                _ => null,
            };
        }
    }
}