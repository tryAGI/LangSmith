
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum OrgMemberIdentityProvisioningMethod
    {
        /// <summary>
        ///
        /// </summary>
        Oidc_jit,
        /// <summary>
        ///
        /// </summary>
        Saml_jit,
        /// <summary>
        ///
        /// </summary>
        Scim,
        /// <summary>
        ///
        /// </summary>
        SsoGroups,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OrgMemberIdentityProvisioningMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OrgMemberIdentityProvisioningMethod value)
        {
            return value switch
            {
                OrgMemberIdentityProvisioningMethod.Oidc_jit => "oidc:jit",
                OrgMemberIdentityProvisioningMethod.Saml_jit => "saml:jit",
                OrgMemberIdentityProvisioningMethod.Scim => "scim",
                OrgMemberIdentityProvisioningMethod.SsoGroups => "sso_groups",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OrgMemberIdentityProvisioningMethod? ToEnum(string value)
        {
            return value switch
            {
                "oidc:jit" => OrgMemberIdentityProvisioningMethod.Oidc_jit,
                "saml:jit" => OrgMemberIdentityProvisioningMethod.Saml_jit,
                "scim" => OrgMemberIdentityProvisioningMethod.Scim,
                "sso_groups" => OrgMemberIdentityProvisioningMethod.SsoGroups,
                _ => null,
            };
        }
    }
}