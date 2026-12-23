
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum OrgsOrgMemberEnrichedProvisioningMethod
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
    public static class OrgsOrgMemberEnrichedProvisioningMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OrgsOrgMemberEnrichedProvisioningMethod value)
        {
            return value switch
            {
                OrgsOrgMemberEnrichedProvisioningMethod.Oidc_jit => "oidc:jit",
                OrgsOrgMemberEnrichedProvisioningMethod.Saml_jit => "saml:jit",
                OrgsOrgMemberEnrichedProvisioningMethod.Scim => "scim",
                OrgsOrgMemberEnrichedProvisioningMethod.SsoGroups => "sso_groups",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OrgsOrgMemberEnrichedProvisioningMethod? ToEnum(string value)
        {
            return value switch
            {
                "oidc:jit" => OrgsOrgMemberEnrichedProvisioningMethod.Oidc_jit,
                "saml:jit" => OrgsOrgMemberEnrichedProvisioningMethod.Saml_jit,
                "scim" => OrgsOrgMemberEnrichedProvisioningMethod.Scim,
                "sso_groups" => OrgsOrgMemberEnrichedProvisioningMethod.SsoGroups,
                _ => null,
            };
        }
    }
}