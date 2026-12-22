
#nullable enable

namespace LangSmith
{
    /// <summary>
    ///
    /// </summary>
    public enum OrganizationListItemSignInMethod
    {
        /// <summary>
        ///
        /// </summary>
        Sso,
        /// <summary>
        ///
        /// </summary>
        Standard,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class OrganizationListItemSignInMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this OrganizationListItemSignInMethod value)
        {
            return value switch
            {
                OrganizationListItemSignInMethod.Sso => "sso",
                OrganizationListItemSignInMethod.Standard => "standard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static OrganizationListItemSignInMethod? ToEnum(string value)
        {
            return value switch
            {
                "sso" => OrganizationListItemSignInMethod.Sso,
                "standard" => OrganizationListItemSignInMethod.Standard,
                _ => null,
            };
        }
    }
}