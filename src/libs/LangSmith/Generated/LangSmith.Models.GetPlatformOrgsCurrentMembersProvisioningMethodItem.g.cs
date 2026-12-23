
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPlatformOrgsCurrentMembersProvisioningMethodItem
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
    public static class GetPlatformOrgsCurrentMembersProvisioningMethodItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPlatformOrgsCurrentMembersProvisioningMethodItem value)
        {
            return value switch
            {
                GetPlatformOrgsCurrentMembersProvisioningMethodItem.Oidc_jit => "oidc:jit",
                GetPlatformOrgsCurrentMembersProvisioningMethodItem.Saml_jit => "saml:jit",
                GetPlatformOrgsCurrentMembersProvisioningMethodItem.Scim => "scim",
                GetPlatformOrgsCurrentMembersProvisioningMethodItem.SsoGroups => "sso_groups",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPlatformOrgsCurrentMembersProvisioningMethodItem? ToEnum(string value)
        {
            return value switch
            {
                "oidc:jit" => GetPlatformOrgsCurrentMembersProvisioningMethodItem.Oidc_jit,
                "saml:jit" => GetPlatformOrgsCurrentMembersProvisioningMethodItem.Saml_jit,
                "scim" => GetPlatformOrgsCurrentMembersProvisioningMethodItem.Scim,
                "sso_groups" => GetPlatformOrgsCurrentMembersProvisioningMethodItem.SsoGroups,
                _ => null,
            };
        }
    }
}