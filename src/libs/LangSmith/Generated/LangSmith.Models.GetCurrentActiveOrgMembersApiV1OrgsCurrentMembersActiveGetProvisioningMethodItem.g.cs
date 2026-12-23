
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem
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
    public static class GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem value)
        {
            return value switch
            {
                GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem.Oidc_jit => "oidc:jit",
                GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem.Saml_jit => "saml:jit",
                GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem.Scim => "scim",
                GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem.SsoGroups => "sso_groups",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem? ToEnum(string value)
        {
            return value switch
            {
                "oidc:jit" => GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem.Oidc_jit,
                "saml:jit" => GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem.Saml_jit,
                "scim" => GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem.Scim,
                "sso_groups" => GetCurrentActiveOrgMembersApiV1OrgsCurrentMembersActiveGetProvisioningMethodItem.SsoGroups,
                _ => null,
            };
        }
    }
}